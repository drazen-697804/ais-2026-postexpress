namespace PostExpress.BLL.Services;

/// <summary>
/// Poslovno pravilo: cena = (osnovna cena + tezina * cena po kg) * mnozilac zone.
/// </summary>
public static class PriceCalculator
{
    public const decimal BasePrice = 250m;   // RSD
    public const decimal PricePerKg = 80m;   // RSD
    public const decimal MinWeightKg = 0.1m;
    public const decimal MaxWeightKg = 30m;

    public static decimal ZoneMultiplier(int zone) => zone switch
    {
        1 => 1.00m,
        2 => 1.25m,
        3 => 1.50m,
        _ => throw new ArgumentOutOfRangeException(nameof(zone), "Zona mora biti 1, 2 ili 3.")
    };

    public static decimal Calculate(decimal weightKg, int zone)
        => Math.Round((BasePrice + weightKg * PricePerKg) * ZoneMultiplier(zone), 2);
}
