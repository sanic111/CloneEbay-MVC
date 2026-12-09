namespace Services.Security;

/// <summary>BCrypt (adaptive hash + random salt). The hash (60 chars) fits [User].[password] NVARCHAR(255).</summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 11;

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string hash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash)) return false;
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (Exception)
        {
            // malformed hash (e.g. a legacy plain text value) -> never authenticate
            return false;
        }
    }
}
