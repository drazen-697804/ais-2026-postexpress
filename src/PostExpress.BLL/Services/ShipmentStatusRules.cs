using PostExpress.DAL.Models;

namespace PostExpress.BLL.Services;

/// <summary>
/// Poslovno pravilo: dozvoljeni prelazi izmedju statusa posiljke.
/// Kreirana -> Preuzeta | Otkazana
/// Preuzeta -> U transportu
/// U transportu -> Isporucena | Neuspela isporuka
/// Neuspela isporuka -> U transportu (najvise 3 pokusaja) | Otkazana (posle 3. neuspeha)
/// </summary>
public static class ShipmentStatusRules
{
    public const int MaxFailedAttempts = 3;

    public static string Text(ShipmentStatus status) => status switch
    {
        ShipmentStatus.Created => "Kreirana",
        ShipmentStatus.PickedUp => "Preuzeta",
        ShipmentStatus.InTransit => "U transportu",
        ShipmentStatus.Delivered => "Isporučena",
        ShipmentStatus.DeliveryFailed => "Neuspela isporuka",
        ShipmentStatus.Cancelled => "Otkazana",
        _ => status.ToString()
    };

    public static IReadOnlyList<ShipmentStatus> NextStatuses(ShipmentStatus from, int failedAttempts) => from switch
    {
        ShipmentStatus.Created => new[] { ShipmentStatus.PickedUp, ShipmentStatus.Cancelled },
        ShipmentStatus.PickedUp => new[] { ShipmentStatus.InTransit },
        ShipmentStatus.InTransit => new[] { ShipmentStatus.Delivered, ShipmentStatus.DeliveryFailed },
        ShipmentStatus.DeliveryFailed => failedAttempts < MaxFailedAttempts
            ? new[] { ShipmentStatus.InTransit }
            : new[] { ShipmentStatus.Cancelled },
        _ => Array.Empty<ShipmentStatus>()
    };

    /// <returns>null ako je prelaz dozvoljen, inace poruka o gresci.</returns>
    public static string? Validate(ShipmentStatus from, ShipmentStatus to, int failedAttempts)
    {
        if (from == ShipmentStatus.Delivered || from == ShipmentStatus.Cancelled)
            return $"Pošiljka je u završnom statusu '{Text(from)}' i ne može se menjati.";

        if (from == ShipmentStatus.DeliveryFailed && to == ShipmentStatus.InTransit
            && failedAttempts >= MaxFailedAttempts)
            return $"Dostignut je maksimalan broj pokušaja isporuke ({MaxFailedAttempts}). Pošiljka se može samo otkazati.";

        if (!NextStatuses(from, failedAttempts).Contains(to))
            return $"Promena statusa iz '{Text(from)}' u '{Text(to)}' nije dozvoljena.";

        return null;
    }
}
