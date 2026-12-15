namespace BusinessObjects.Helpers;

/// <summary>Product.shipsTo is "Worldwide" or a comma separated list of ISO country codes.</summary>
public static class ShippingRules
{
    public const string Worldwide = "Worldwide";

    public static bool ShipsTo(string? shipsTo, string? countryCode)
    {
        if (string.IsNullOrWhiteSpace(shipsTo)) return true;
        if (shipsTo.Trim().Equals(Worldwide, StringComparison.OrdinalIgnoreCase)) return true;
        if (string.IsNullOrWhiteSpace(countryCode)) return false;
        return shipsTo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Contains(countryCode.Trim(), StringComparer.OrdinalIgnoreCase);
    }
}
