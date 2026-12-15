namespace BusinessObjects.Helpers;

public static class TextHelper
{
    /// <summary>"johndoe" -> "j***e" (feedback shows masked buyer names).</summary>
    public static string MaskName(string? name)
    {
        var s = (name ?? "").Trim();
        if (s.Length == 0) return "a***z";
        if (s.Length == 1) return s + "***" + s;
        return s[0] + "***" + s[^1];
    }

    /// <summary>"Tech Seller" -> "TS"</summary>
    public static string Initials(string? name)
    {
        var parts = (name ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0) return "?";
        if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
        return (parts[0][0].ToString() + parts[^1][0]).ToUpperInvariant();
    }

    /// <summary>Splits a keyword box into distinct words (max 8).</summary>
    public static List<string> Words(string? text) => (text ?? "")
        .Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase).Take(8).ToList();
}
