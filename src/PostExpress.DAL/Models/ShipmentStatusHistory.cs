namespace PostExpress.DAL.Models;

public class ShipmentStatusHistory
{
    public int Id { get; set; }

    public int ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;

    public ShipmentStatus Status { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.Now;

    public int ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;

    /// <summary>Napomena, npr. razlog neuspele isporuke.</summary>
    public string? Note { get; set; }
}
