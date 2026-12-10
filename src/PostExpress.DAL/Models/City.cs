namespace PostExpress.DAL.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    /// <summary>Zona dostave (1-3), koristi se za obracun cene.</summary>
    public int Zone { get; set; }

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
