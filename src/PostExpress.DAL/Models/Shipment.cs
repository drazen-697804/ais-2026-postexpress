namespace PostExpress.DAL.Models;

public class Shipment
{
    public int Id { get; set; }

    /// <summary>Automatski generisan broj, npr. PE-20261208-000123</summary>
    public string TrackingNumber { get; set; } = string.Empty;

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public string RecipientName { get; set; } = string.Empty;
    public string RecipientPhone { get; set; } = string.Empty;
    public string RecipientAddress { get; set; } = string.Empty;

    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public decimal WeightKg { get; set; }
    public decimal Price { get; set; }

    public ShipmentStatus Status { get; set; } = ShipmentStatus.Created;
    public int FailedAttempts { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int? CourierId { get; set; }
    public User? Courier { get; set; }

    public ICollection<ShipmentStatusHistory> StatusHistory { get; set; } = new List<ShipmentStatusHistory>();
}
