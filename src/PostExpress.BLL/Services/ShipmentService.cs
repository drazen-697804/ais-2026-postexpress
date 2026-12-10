using Microsoft.EntityFrameworkCore;
using PostExpress.BLL.Common;
using PostExpress.BLL.Interfaces;
using PostExpress.BLL.Models;
using PostExpress.DAL;
using PostExpress.DAL.Models;

namespace PostExpress.BLL.Services;

public class ShipmentService : IShipmentService
{
    private const string NotFound = "Pošiljka nije pronađena.";

    private readonly PostExpressDbContext _db;

    public ShipmentService(PostExpressDbContext db) => _db = db;

    // ---------------------------------------------------------------- cena

    public async Task<Result<decimal>> CalculatePriceAsync(decimal weightKg, int cityId)
    {
        var weightError = ValidateWeight(weightKg);
        if (weightError != null) return Result.Fail<decimal>(weightError);

        var city = await _db.Cities.AsNoTracking().FirstOrDefaultAsync(c => c.Id == cityId);
        if (city == null) return Result.Fail<decimal>("Izabrani grad ne postoji.");

        return Result.Ok(PriceCalculator.Calculate(weightKg, city.Zone));
    }

    // ------------------------------------------------------- kreiranje

    public async Task<Result<ShipmentDto>> CreateAsync(int senderId, CreateShipmentRequest request)
    {
        var name = request.RecipientName?.Trim() ?? string.Empty;
        var phone = request.RecipientPhone?.Trim() ?? string.Empty;
        var address = request.RecipientAddress?.Trim() ?? string.Empty;

        if (name.Length == 0) return Result.Fail<ShipmentDto>("Ime primaoca je obavezno.");
        if (phone.Length == 0) return Result.Fail<ShipmentDto>("Telefon primaoca je obavezan.");
        if (address.Length == 0) return Result.Fail<ShipmentDto>("Adresa primaoca je obavezna.");

        var weightError = ValidateWeight(request.WeightKg);
        if (weightError != null) return Result.Fail<ShipmentDto>(weightError);

        var city = await _db.Cities.FirstOrDefaultAsync(c => c.Id == request.CityId);
        if (city == null) return Result.Fail<ShipmentDto>("Izabrani grad ne postoji.");

        var sender = await _db.Users.FirstOrDefaultAsync(u => u.Id == senderId && u.IsActive);
        if (sender == null) return Result.Fail<ShipmentDto>("Pošiljalac nije pronađen.");

        var now = DateTime.Now;
        var shipment = new Shipment
        {
            TrackingNumber = await GenerateTrackingNumberAsync(now),
            SenderId = senderId,
            RecipientName = name,
            RecipientPhone = phone,
            RecipientAddress = address,
            CityId = city.Id,
            WeightKg = request.WeightKg,
            Price = PriceCalculator.Calculate(request.WeightKg, city.Zone),
            Status = ShipmentStatus.Created,
            CreatedAt = now
        };
        shipment.StatusHistory.Add(new ShipmentStatusHistory
        {
            Status = ShipmentStatus.Created,
            ChangedAt = now,
            ChangedByUserId = senderId,
            Note = "Pošiljka kreirana."
        });

        _db.Shipments.Add(shipment);
        await _db.SaveChangesAsync();

        var created = await FullQuery().AsNoTracking().FirstAsync(s => s.Id == shipment.Id);
        return Result.Ok(ToDto(created, withHistory: true));
    }

    /// <summary>Format: PE-yyyyMMdd-NNNNNN (prefiks, datum, redni broj u toku dana).</summary>
    private async Task<string> GenerateTrackingNumberAsync(DateTime now)
    {
        var start = now.Date;
        var end = start.AddDays(1);
        var countToday = await _db.Shipments.CountAsync(s => s.CreatedAt >= start && s.CreatedAt < end);
        return $"PE-{start:yyyyMMdd}-{countToday + 1:D6}";
    }

    // ---------------------------------------------------------- citanje

    public async Task<List<ShipmentDto>> GetListAsync(int userId, string role, ShipmentStatus? status, string? search)
    {
        var query = BaseQuery().AsNoTracking();

        query = role switch
        {
            RoleNames.Admin => query,
            RoleNames.Courier => query.Where(s => s.CourierId == userId),
            RoleNames.User => query.Where(s => s.SenderId == userId),
            _ => query.Where(s => false)
        };

        if (status.HasValue)
            query = query.Where(s => s.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.TrackingNumber.Contains(term) || s.RecipientName.Contains(term));
        }

        var list = await query.OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id).ToListAsync();
        return list.Select(s => ToDto(s, withHistory: false)).ToList();
    }

    public async Task<Result<ShipmentDto>> GetByIdAsync(int id, int userId, string role)
    {
        var shipment = await FullQuery().AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (shipment == null || !CanAccess(shipment, userId, role))
            return Result.Fail<ShipmentDto>(NotFound);

        return Result.Ok(ToDto(shipment, withHistory: true));
    }

    public async Task<ShipmentDto?> TrackAsync(string trackingNumber)
    {
        var number = trackingNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        if (number.Length == 0) return null;

        var shipment = await FullQuery().AsNoTracking().FirstOrDefaultAsync(s => s.TrackingNumber == number);
        return shipment == null ? null : ToDto(shipment, withHistory: true);
    }

    private static bool CanAccess(Shipment s, int userId, string role) => role switch
    {
        RoleNames.Admin => true,
        RoleNames.Courier => s.CourierId == userId,
        RoleNames.User => s.SenderId == userId,
        _ => false
    };

    // ------------------------------------------------------ dodela kurira

    public async Task<Result> AssignCourierAsync(int shipmentId, int courierId)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId);
        if (shipment == null) return Result.Fail(NotFound);

        var allowed = shipment.Status is ShipmentStatus.Created
                                      or ShipmentStatus.PickedUp
                                      or ShipmentStatus.DeliveryFailed;
        if (!allowed)
            return Result.Fail($"Kurir se ne može dodeliti pošiljci u statusu '{ShipmentStatusRules.Text(shipment.Status)}'.");

        var courier = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == courierId);
        if (courier == null || courier.Role.Name != RoleNames.Courier || !courier.IsActive)
            return Result.Fail("Izabrani kurir ne postoji ili nije aktivan.");

        shipment.CourierId = courierId;
        await _db.SaveChangesAsync();
        return Result.Ok();
    }

    // -------------------------------------------------- promena statusa

    public async Task<Result> ChangeStatusAsync(int shipmentId, ShipmentStatus newStatus,
        int actingUserId, string actingRole, string? note)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId);
        if (shipment == null) return Result.Fail(NotFound);

        // 1) ko sme sta da menja
        switch (actingRole)
        {
            case RoleNames.Admin:
                break;

            case RoleNames.Courier:
                if (shipment.CourierId != actingUserId)
                    return Result.Fail(NotFound);
                if (newStatus == ShipmentStatus.Cancelled)
                    return Result.Fail("Kurir ne može otkazati pošiljku.");
                break;

            case RoleNames.User:
                if (shipment.SenderId != actingUserId)
                    return Result.Fail(NotFound);
                if (newStatus != ShipmentStatus.Cancelled)
                    return Result.Fail("Korisnik može samo da otkaže pošiljku.");
                if (shipment.Status != ShipmentStatus.Created)
                    return Result.Fail("Otkazati se može samo pošiljka u statusu 'Kreirana'.");
                break;

            default:
                return Result.Fail("Nemate pravo da menjate status pošiljke.");
        }

        // 2) da li je prelaz izmedju statusa dozvoljen
        var transitionError = ShipmentStatusRules.Validate(shipment.Status, newStatus, shipment.FailedAttempts);
        if (transitionError != null) return Result.Fail(transitionError);

        // 3) dodatna pravila
        if (newStatus != ShipmentStatus.Cancelled && shipment.CourierId == null)
            return Result.Fail("Pošiljci prvo morate dodeliti kurira.");

        var cleanNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (newStatus == ShipmentStatus.DeliveryFailed)
        {
            if (cleanNote == null)
                return Result.Fail("Za neuspelu isporuku obavezno upišite razlog.");
            shipment.FailedAttempts++;
        }

        shipment.Status = newStatus;
        _db.ShipmentStatusHistories.Add(new ShipmentStatusHistory
        {
            ShipmentId = shipment.Id,
            Status = newStatus,
            ChangedAt = DateTime.Now,
            ChangedByUserId = actingUserId,
            Note = cleanNote
        });

        await _db.SaveChangesAsync();
        return Result.Ok();
    }

    public IReadOnlyList<ShipmentStatus> GetAllowedNextStatuses(ShipmentDto shipment, string role)
    {
        var next = ShipmentStatusRules.NextStatuses(shipment.Status, shipment.FailedAttempts);

        if (role == RoleNames.Admin)
            return next;

        if (role == RoleNames.Courier)
            return next.Where(s => s != ShipmentStatus.Cancelled).ToList();

        if (role == RoleNames.User && shipment.Status == ShipmentStatus.Created)
            return next.Where(s => s == ShipmentStatus.Cancelled).ToList();

        return Array.Empty<ShipmentStatus>();
    }

    // ------------------------------------------------------------ helperi

    private static string? ValidateWeight(decimal weightKg)
    {
        if (weightKg < PriceCalculator.MinWeightKg || weightKg > PriceCalculator.MaxWeightKg)
            return $"Težina mora biti između {PriceCalculator.MinWeightKg} i {PriceCalculator.MaxWeightKg} kg.";
        return null;
    }

    private IQueryable<Shipment> BaseQuery() => _db.Shipments
        .Include(s => s.Sender)
        .Include(s => s.City)
        .Include(s => s.Courier);

    private IQueryable<Shipment> FullQuery() => BaseQuery()
        .Include(s => s.StatusHistory)
        .ThenInclude(h => h.ChangedByUser);

    private static ShipmentDto ToDto(Shipment s, bool withHistory) => new()
    {
        Id = s.Id,
        TrackingNumber = s.TrackingNumber,
        SenderId = s.SenderId,
        SenderName = $"{s.Sender.FirstName} {s.Sender.LastName}",
        RecipientName = s.RecipientName,
        RecipientPhone = s.RecipientPhone,
        RecipientAddress = s.RecipientAddress,
        CityName = s.City.Name,
        WeightKg = s.WeightKg,
        Price = s.Price,
        Status = s.Status,
        StatusText = ShipmentStatusRules.Text(s.Status),
        FailedAttempts = s.FailedAttempts,
        CreatedAt = s.CreatedAt,
        CourierId = s.CourierId,
        CourierName = s.Courier == null ? null : $"{s.Courier.FirstName} {s.Courier.LastName}",
        History = withHistory
            ? s.StatusHistory
                .OrderBy(h => h.ChangedAt).ThenBy(h => h.Id)
                .Select(h => new ShipmentHistoryDto
                {
                    Status = h.Status,
                    StatusText = ShipmentStatusRules.Text(h.Status),
                    ChangedAt = h.ChangedAt,
                    ChangedBy = $"{h.ChangedByUser.FirstName} {h.ChangedByUser.LastName}",
                    Note = h.Note
                }).ToList()
            : new List<ShipmentHistoryDto>()
    };
}
