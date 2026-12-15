using BusinessObjects.Models;

namespace Services;

public interface IAuthService
{
    /// <param name="confirmLinkFactory">(normalizedEmail, token) -> absolute confirmation url (built by the web layer).</param>
    ServiceResult<RegisterResult> Register(RegisterRequest request, Func<string, string, string> confirmLinkFactory);

    ServiceResult ConfirmEmail(string? email, string? token);

    /// <summary>Always succeeds from the caller's point of view, so it cannot be used to discover registered e-mails.</summary>
    ServiceResult ResendConfirmation(string? email, Func<string, string, string> confirmLinkFactory);

    /// <summary>ErrorCode: INVALID_CREDENTIALS | LOCKED | EMAIL_NOT_CONFIRMED.</summary>
    ServiceResult<User> Login(string? email, string? password);
}
