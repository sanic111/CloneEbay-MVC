namespace CloneEbay.Web.Helpers;

/// <summary>Countries offered by "Located in" / "Available to" on the Advanced search page.</summary>
public static class CountryList
{
    public static readonly IReadOnlyList<(string Code, string Name)> All = new List<(string, string)>
    {
        ("US", "United States"), ("CA", "Canada"), ("MX", "Mexico"), ("GB", "United Kingdom"), ("AU", "Australia"),
        ("VN", "Vietnam"), ("JP", "Japan"), ("KR", "South Korea"), ("SG", "Singapore"), ("CN", "China"),
        ("HK", "Hong Kong"), ("TW", "Taiwan"), ("TH", "Thailand"), ("MY", "Malaysia"), ("ID", "Indonesia"),
        ("PH", "Philippines"), ("IN", "India"), ("DE", "Germany"), ("FR", "France"), ("IT", "Italy"),
        ("ES", "Spain"), ("NL", "Netherlands"), ("SE", "Sweden"), ("CH", "Switzerland"), ("IE", "Ireland"),
        ("NZ", "New Zealand"), ("BR", "Brazil"), ("AE", "United Arab Emirates")
    };

    public static string NameOf(string? code) =>
        All.FirstOrDefault(c => c.Code.Equals(code ?? "", StringComparison.OrdinalIgnoreCase)).Name ?? code ?? "";
}
