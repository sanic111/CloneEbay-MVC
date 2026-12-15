using System.Globalization;

namespace BusinessObjects.Helpers;

/// <summary>Prices are stored in USD. The site shows an approximate VND amount like the eBay page does.
/// The rate is a fixed demo rate (taken from the reference page: US $30.00 ~ 782,340.00 VND).</summary>
public static class CurrencyHelper
{
    public const decimal UsdToVnd = 26078m;

    public static decimal ToVnd(decimal usd) => Math.Round(usd * UsdToVnd, 2, MidpointRounding.AwayFromZero);

    public static decimal ToUsd(decimal vnd) => Math.Round(vnd / UsdToVnd, 2, MidpointRounding.AwayFromZero);

    /// <summary>"782,340.00"</summary>
    public static string Vnd(decimal usd) => ToVnd(usd).ToString("N2", CultureInfo.InvariantCulture);
}
