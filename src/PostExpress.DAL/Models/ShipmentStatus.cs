namespace PostExpress.DAL.Models;

public enum ShipmentStatus
{
    Created = 1,        // Kreirana
    PickedUp = 2,       // Preuzeta
    InTransit = 3,      // U transportu
    Delivered = 4,      // Isporucena
    DeliveryFailed = 5, // Neuspela isporuka
    Cancelled = 6       // Otkazana
}
