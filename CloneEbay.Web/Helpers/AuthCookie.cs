namespace CloneEbay.Web.Helpers;

/// <summary>The JWT lives in an HttpOnly cookie (JavaScript cannot read it -> safer against XSS).</summary>
public static class AuthCookie
{
    public const string Name = "access_token";

    public static void Issue(HttpContext context, string token, DateTimeOffset? expires)
    {
        context.Response.Cookies.Append(Name, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = expires // null = session cookie
        });
    }

    public static void Clear(HttpContext context)
    {
        context.Response.Cookies.Delete(Name, new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });
    }
}
