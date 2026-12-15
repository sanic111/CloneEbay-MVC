using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusinessObjects.Constants;
using BusinessObjects.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Services.Security;

public interface IJwtTokenService
{
    /// <summary>Creates a signed JWT for the user. lifetime = null uses Jwt:DefaultExpireMinutes.</summary>
    string Generate(User user, TimeSpan? lifetime = null);
}

/// <summary>
/// Claims use plain names (sub, name, email, role, picture) and the web project turns off the
/// inbound claim type mapping, so the same names are read back on every request.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public string Generate(User user, TimeSpan? lifetime = null)
    {
        var life = lifetime ?? TimeSpan.FromMinutes(_settings.DefaultExpireMinutes);

        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("name", user.Username ?? ""),
            new("email", user.Email ?? ""),
            new("role", user.Role ?? Roles.Buyer),
            new("jti", Guid.NewGuid().ToString())
        };
        if (!string.IsNullOrWhiteSpace(user.AvatarURL))
            claims.Add(new Claim("picture", user.AvatarURL!));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.Add(life),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
