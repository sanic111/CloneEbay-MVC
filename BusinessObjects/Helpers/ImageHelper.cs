using System.Text.Json;
using System.Text.RegularExpressions;

namespace BusinessObjects.Helpers;

/// <summary>
/// Product.images is a single NVARCHAR(MAX) column. Accepted formats:
///   1) JSON array:            ["https://a/1.jpg","https://a/2.jpg"]
///   2) separated by ; | or newline:   https://a/1.jpg;https://a/2.jpg
/// Only http(s) urls and relative paths are returned (javascript:, data: ... are dropped).
/// </summary>
public static class ImageHelper
{
    public const string Placeholder = "/images/no-image.svg";

    private static readonly Regex Splitter =
        new(@"[;|\r\n]+|,\s*(?=https?://|/)", RegexOptions.Compiled);

    public static List<string> Parse(string? raw)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(raw)) return result;

        raw = raw.Trim();
        if (raw.StartsWith("["))
        {
            try
            {
                var arr = JsonSerializer.Deserialize<List<string>>(raw);
                if (arr != null)
                {
                    foreach (var s in arr)
                    {
                        var t = (s ?? "").Trim();
                        if (t.Length > 0 && IsSafe(t)) result.Add(t);
                    }
                    return result;
                }
            }
            catch (JsonException)
            {
                // not valid json -> fall through to the separator based parser
            }
        }

        foreach (var part in Splitter.Split(raw))
        {
            var t = part.Trim();
            if (t.Length > 0 && IsSafe(t)) result.Add(t);
        }
        return result;
    }

    /// <summary>First image or the placeholder.</summary>
    public static string First(string? raw) => Parse(raw).FirstOrDefault() ?? Placeholder;

    private static bool IsSafe(string s)
    {
        if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            s.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return true;
        if (s.StartsWith("//")) return false;
        return !s.Contains(':');
    }
}
