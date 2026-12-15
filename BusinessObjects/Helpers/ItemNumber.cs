namespace BusinessObjects.Helpers;

/// <summary>eBay shows a 12 digit "item number". Here it is the product id shifted by 100,000,000,000,
/// so the number is stable and can be typed into "Enter keywords or item number".</summary>
public static class ItemNumber
{
    public const long Offset = 100_000_000_000L;

    public static long Format(int productId) => Offset + productId;

    /// <summary>Accepts the long item number; with <paramref name="allowPlainId"/> also a short product id.</summary>
    public static bool TryParse(string? text, bool allowPlainId, out int productId)
    {
        productId = 0;
        var s = (text ?? "").Trim().Replace(" ", "").Replace(",", "");
        if (s.Length == 0 || s.Length > 13 || !s.All(char.IsAsciiDigit)) return false;
        if (!long.TryParse(s, out var n)) return false;
        long id;
        if (n > Offset) id = n - Offset;
        else if (allowPlainId && s.Length <= 9) id = n;
        else return false;
        if (id <= 0 || id > int.MaxValue) return false;
        productId = (int)id;
        return true;
    }
}
