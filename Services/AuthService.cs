using System.Security.Cryptography;
using System.Text;
using BusinessObjects.Constants;
using BusinessObjects.Models;
using Microsoft.Extensions.Logging;
using Repositories;
using Services.Email;
using Services.Security;
using Services.Validation;

namespace Services;

/// <summary>Member 1: register, confirm e-mail, login.</summary>
public class AuthService : IAuthService
{
    private static readonly TimeSpan ConfirmTokenLifetime = TimeSpan.FromHours(24);

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository users, IPasswordHasher hasher, IEmailService emailService, ILogger<AuthService> logger)
    {
        _users = users;
        _hasher = hasher;
        _emailService = emailService;
        _logger = logger;
    }

    private static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private static bool TokenEquals(string? expected, string? actual)
    {
        if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(actual)) return false;
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));
    }

    public ServiceResult<RegisterResult> Register(RegisterRequest request, Func<string, string, string> confirmLinkFactory)
    {
        var error = ValidationHelper.Required(request.Username, "Username", 100)
                    ?? ValidationHelper.Email(request.Email, "Email", 100)
                    ?? ValidationHelper.Password(request.Password);
        if (error != null) return ServiceResult<RegisterResult>.Fail(error, "VALIDATION");

        if (request.Password != request.ConfirmPassword)
            return ServiceResult<RegisterResult>.Fail("Confirm password does not match the password.", "VALIDATION");

        var email = ValidationHelper.NormalizeEmail(request.Email!);
        if (_users.EmailExists(email))
            return ServiceResult<RegisterResult>.Fail("This email is already registered.", "EMAIL_EXISTS");

        var token = NewToken();
        var user = new User
        {
            Username = request.Username!.Trim(),
            Email = email,
            Password = _hasher.Hash(request.Password!),
            Role = Roles.Buyer,
            EmailConfirmed = false,
            EmailConfirmToken = token,
            EmailTokenExpiry = DateTime.UtcNow.Add(ConfirmTokenLifetime),
            IsLocked = false,
            CreatedAt = DateTime.Now
        };

        var saved = _users.Add(user);
        if (saved == null)
            return ServiceResult<RegisterResult>.Fail("This email is already registered.", "EMAIL_EXISTS");

        var link = confirmLinkFactory(email, token);
        var sent = _emailService.Send(email, "Confirm your CloneEbay account",
            EmailTemplates.ConfirmEmail(saved.Username ?? "", link));

        _logger.LogInformation("User {UserId} registered, confirmation e-mail sent: {Sent}", saved.Id, sent);

        return ServiceResult<RegisterResult>.Ok(
            new RegisterResult { Email = email, ConfirmLink = link, EmailSent = sent },
            "Registration successful. Please confirm your e-mail.");
    }

    public ServiceResult ConfirmEmail(string? email, string? token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return ServiceResult.Fail("Invalid confirmation link.", "INVALID_LINK");

        var user = _users.GetByEmail(ValidationHelper.NormalizeEmail(email));
        if (user == null) return ServiceResult.Fail("Invalid confirmation link.", "INVALID_LINK");

        if (user.EmailConfirmed) return ServiceResult.Ok("Your e-mail is already confirmed. You can log in.");

        if (user.EmailTokenExpiry == null || user.EmailTokenExpiry < DateTime.UtcNow)
            return ServiceResult.Fail("This confirmation link has expired. Please request a new one.", "TOKEN_EXPIRED");

        if (!TokenEquals(user.EmailConfirmToken, token))
        {
            _logger.LogWarning("Wrong e-mail confirmation token for user {UserId}", user.Id);
            return ServiceResult.Fail("Invalid confirmation link.", "INVALID_LINK");
        }

        _users.ConfirmEmail(user.Id);
        _logger.LogInformation("User {UserId} confirmed the e-mail address", user.Id);
        return ServiceResult.Ok("E-mail confirmed. You can log in now.");
    }

    public ServiceResult ResendConfirmation(string? email, Func<string, string, string> confirmLinkFactory)
    {
        const string neutral = "If this e-mail belongs to an account that is not confirmed yet, a new confirmation link has been sent.";

        if (!ValidationHelper.IsValidEmail(email)) return ServiceResult.Ok(neutral);

        var normalized = ValidationHelper.NormalizeEmail(email!);
        var user = _users.GetByEmail(normalized);
        if (user == null || user.EmailConfirmed) return ServiceResult.Ok(neutral);

        var token = NewToken();
        _users.SetConfirmToken(user.Id, token, DateTime.UtcNow.Add(ConfirmTokenLifetime));
        _emailService.Send(normalized, "Confirm your CloneEbay account",
            EmailTemplates.ConfirmEmail(user.Username ?? "", confirmLinkFactory(normalized, token)));

        return ServiceResult.Ok(neutral);
    }

    public ServiceResult<User> Login(string? email, string? password)
    {
        const string invalid = "Invalid email or password.";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return ServiceResult<User>.Fail(invalid, "INVALID_CREDENTIALS");

        var user = _users.GetByEmail(ValidationHelper.NormalizeEmail(email));

        // the password is checked first: the other states are only revealed to the real owner
        if (user == null || !_hasher.Verify(password, user.Password ?? ""))
        {
            _logger.LogWarning("Failed login attempt for {Email}", email.Trim());
            return ServiceResult<User>.Fail(invalid, "INVALID_CREDENTIALS");
        }

        if (user.IsLocked)
            return ServiceResult<User>.Fail("Your account has been locked. Please contact support.", "LOCKED");

        if (!user.EmailConfirmed)
            return ServiceResult<User>.Fail("Please confirm your e-mail address before logging in.", "EMAIL_NOT_CONFIRMED");

        _logger.LogInformation("User {UserId} ({Role}) logged in", user.Id, user.Role);
        return ServiceResult<User>.Ok(user);
    }
}
