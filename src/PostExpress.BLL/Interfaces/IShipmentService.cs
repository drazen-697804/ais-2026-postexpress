using PostExpress.BLL.Common;
using PostExpress.BLL.Models;
using PostExpress.DAL.Models;

namespace PostExpress.BLL.Interfaces;

public interface IShipmentService
{
    Task<Result<decimal>> CalculatePriceAsync(decimal weightKg, int cityId);
    Task<Result<ShipmentDto>> CreateAsync(int senderId, CreateShipmentRequest request);

    /// <summary>Admin vidi sve, kurir svoje dodeljene, korisnik svoje poslate.</summary>
    Task<List<ShipmentDto>> GetListAsync(int userId, string role, ShipmentStatus? status, string? search);
    Task<Result<ShipmentDto>> GetByIdAsync(int id, int userId, string role);

    /// <summary>Javno pracenje po broju posiljke.</summary>
    Task<ShipmentDto?> TrackAsync(string trackingNumber);

    Task<Result> AssignCourierAsync(int shipmentId, int courierId);
    Task<Result> ChangeStatusAsync(int shipmentId, ShipmentStatus newStatus, int actingUserId, string actingRole, string? note);

    /// <summary>Statusi na koje data uloga sme da prebaci posiljku (za prikaz dugmadi u UI).</summary>
    IReadOnlyList<ShipmentStatus> GetAllowedNextStatuses(ShipmentDto shipment, string role);
}
