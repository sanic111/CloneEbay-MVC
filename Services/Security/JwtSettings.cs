namespace Services.Security;

/// <summary>Bound from the "Jwt" section. In production override Jwt__Key with an environment variable / secret.</summary>
public class JwtSettings
{
    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "CloneEbay";
    public string Audience { get; set; } = "CloneEbayUsers";
    public int DefaultExpireMinutes { get; set; } = 120;
}
