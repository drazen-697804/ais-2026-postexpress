using PostExpress.DAL.Models;

namespace PostExpress.BLL.Models;

public class CreateShipmentRequest
{
    public string RecipientName { get; set; } = string.Empty;
    public string RecipientPhone { get; set; } = string.Empty;
    public string RecipientAddress { get; set; } = string.Empty;
    public int CityId { get; set; }
    public decimal WeightKg { get; set; }
}

public class ShipmentHistoryDto
{
    public ShipmentStatus Status { get; init; }
    public string StatusText { get; init; } = string.Empty;
    public DateTime ChangedAt { get; init; }
    public string ChangedBy { get; init; } = string.Empty;
    public string? Note { get; init; }
}

public class ShipmentDto
{
    public int Id { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;

    public int SenderId { get; init; }
    public string SenderName { get; init; } = string.Empty;

    public string RecipientName { get; init; } = string.Empty;
    public string RecipientPhone { get; init; } = string.Empty;
    public string RecipientAddress { get; init; } = string.Empty;
    public string CityName { get; init; } = string.Empty;

    public decimal WeightKg { get; init; }
    public decimal Price { get; init; }

    public ShipmentStatus Status { get; init; }
    public string StatusText { get; init; } = string.Empty;
    public int FailedAttempts { get; init; }
    public DateTime CreatedAt { get; init; }

    public int? CourierId { get; init; }
    public string? CourierName { get; init; }

    public List<ShipmentHistoryDto> History { get; init; } = new();
}
