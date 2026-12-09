using System.Text.RegularExpressions;

namespace Services.Validation;

public static class ValidationHelper
{
    public const int PasswordMinLength = 8;
    /// <summary>BCrypt only uses the first 72 bytes of a password.</summary>
    public const int PasswordMaxLength = 72;

    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public static bool IsValidEmail(string? email) =>
        !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());

    /// <summary>Returns an error message or null when valid.</summary>
    public static string? Required(string? value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) return $"{field} is required.";
        if (value.Trim().Length > maxLength) return $"{field} must not exceed {maxLength} characters.";
        return null;
    }

    public static string? Optional(string? value, string field, int maxLength)
    {
        if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength)
            return $"{field} must not exceed {maxLength} characters.";
        return null;
    }

    public static string? Email(string? email, string field = "Email", int maxLength = 100)
    {
        var err = Required(email, field, maxLength);
        if (err != null) return err;
        return IsValidEmail(email) ? null : $"{field} is not a valid email address.";
    }

    /// <summary>8-72 characters with at least one letter and one digit.</summary>
    public static string? Password(string? password, string field = "Password")
    {
        if (string.IsNullOrEmpty(password)) return $"{field} is required.";
        if (password.Length < PasswordMinLength || password.Length > PasswordMaxLength)
            return $"{field} must be between {PasswordMinLength} and {PasswordMaxLength} characters.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return $"{field} must contain at least one letter and one digit.";
        return null;
    }
}
