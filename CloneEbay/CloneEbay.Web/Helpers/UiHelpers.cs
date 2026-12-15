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
}
