using System.Security.Claims;

namespace CloneEbay.Web.Helpers;

public static class ClaimsExtensions
{
    /// <summary>Id of the logged in user (0 when anonymous).</summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(value, out var id) ? id : 0;
    }

    /// <summary>Time left before the JWT expires (used to re-issue the token with the same lifetime).</summary>
    public static TimeSpan? RemainingLifetime(this ClaimsPrincipal user)
    {
        var exp = user.FindFirst("exp")?.Value;
        if (!long.TryParse(exp, out var seconds)) return null;
        var left = DateTimeOffset.FromUnixTimeSeconds(seconds) - DateTimeOffset.UtcNow;
        return left > TimeSpan.Zero ? left : null;
    }
}
