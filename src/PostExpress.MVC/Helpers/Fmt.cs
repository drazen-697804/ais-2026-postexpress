using System.Globalization;
using PostExpress.DAL.Models;

namespace PostExpress.MVC.Helpers;

/// <summary>Pomocne metode za prikaz u pogledima (format cene, datuma, boje statusa).</summary>
public static class Fmt
{
    private static readonly CultureInfo Sr = CultureInfo.GetCultureInfo("sr-Latn-RS");

    public static string Money(decimal value) => value.ToString("N2", Sr) + " RSD";

    public static string Weight(decimal value) => value.ToString("0.##", Sr) + " kg";

    public static string Date(DateTime value) => value.ToString("dd.MM.yyyy. HH:mm", CultureInfo.InvariantCulture);

    public static string BadgeClass(ShipmentStatus status) => status switch
    {
        ShipmentStatus.Created => "bg-secondary",
        ShipmentStatus.PickedUp => "bg-info text-dark",
        ShipmentStatus.InTransit => "bg-primary",
        ShipmentStatus.Delivered => "bg-success",
        ShipmentStatus.DeliveryFailed => "bg-warning text-dark",
        ShipmentStatus.Cancelled => "bg-dark",
        _ => "bg-secondary"
    };

    /// <summary>Tekst dugmeta za promenu statusa.</summary>
    public static string ActionLabel(ShipmentStatus status) => status switch
    {
        ShipmentStatus.PickedUp => "Označi kao preuzetu",
        ShipmentStatus.InTransit => "Pošalji u transport",
        ShipmentStatus.Delivered => "Označi kao isporučenu",
        ShipmentStatus.DeliveryFailed => "Neuspela isporuka",
        ShipmentStatus.Cancelled => "Otkaži pošiljku",
        _ => status.ToString()
    };

    public static string ActionButtonClass(ShipmentStatus status) => status switch
    {
        ShipmentStatus.Delivered => "btn-success",
        ShipmentStatus.DeliveryFailed => "btn-warning",
        ShipmentStatus.Cancelled => "btn-outline-danger",
        _ => "btn-primary"
    };
}
