using System.Globalization;
namespace CloneEbay.Web.Helpers;

public static class UiHelpers
{
    /// <summary>4.2 -> "★★★★☆"</summary>
    public static string Stars(double? average)
    {
        var filled = (int)Math.Round(average ?? 0, MidpointRounding.AwayFromZero);
        filled = Math.Clamp(filled, 0, 5);
        return new string('★', filled) + new string('☆', 5 - filled);
    }

    public static string Money(decimal value) => "$" + value.ToString("N2");

    /// <summary>"782,340.00" - approximate VND amount of a USD price.</summary>
    public static string Vnd(decimal usd) => BusinessObjects.Helpers.CurrencyHelper.Vnd(usd);

    /// <summary>1700000 -> "1.7M", 12450 -> "12.4K" (seller "items sold").</summary>
    public static string Compact(int n) => n switch
    {
        >= 1_000_000 => (n / 1_000_000d).ToString("0.#", CultureInfo.InvariantCulture) + "M",
        >= 10_000 => (n / 1_000d).ToString("0.#", CultureInfo.InvariantCulture) + "K",
        _ => n.ToString("N0", CultureInfo.InvariantCulture)
    };

    /// <summary>Stable pastel-free colour for the seller avatar circle.</summary>
    public static string AvatarColor(string? name)
    {
        string[] palette = { "#5fb335", "#0968f6", "#e43850", "#f5a623", "#7b4bd1", "#0f8f8f" };
        var h = 0;
        foreach (var ch in name ?? "") h = (h * 31 + ch) & 0x7fffffff;
        return palette[h % palette.Length];
    }
}
