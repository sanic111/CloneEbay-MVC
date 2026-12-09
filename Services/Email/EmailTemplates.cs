using System.Net;

namespace Services.Email;

public static class EmailTemplates
{
    public static string ConfirmEmail(string username, string link)
    {
        var name = WebUtility.HtmlEncode(username);
        var url = WebUtility.HtmlEncode(link);
        return $@"<div style=""font-family:Arial,sans-serif"">
<h2>Welcome to CloneEbay, {name}!</h2>
<p>Please confirm your e-mail address to activate your account:</p>
<p><a href=""{url}"" style=""background:#0d6efd;color:#fff;padding:10px 18px;border-radius:4px;text-decoration:none"">Confirm my e-mail</a></p>
<p>If the button does not work, copy this link into your browser:<br/>{url}</p>
<p style=""color:#888"">The link is valid for 24 hours. If you did not create an account you can ignore this message.</p>
</div>";
    }
}
