using BusinessObjects.Constants;
using Microsoft.Extensions.Logging.Abstractions;
using Services;
using Services.Security;
using Xunit;

namespace CloneEbay.Tests;

public class AuthServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeEmailService _email = new();
    private readonly AuthService _auth;
    private string _lastToken = "";

    public AuthServiceTests()
    {
        _auth = new AuthService(_users, new BCryptPasswordHasher(), _email, NullLogger<AuthService>.Instance);
    }

    private string Link(string email, string token)
    {
        _lastToken = token;
        return $"https://localhost/Auth/ConfirmEmail?email={email}&token={token}";
    }

    private static RegisterRequest Request(string email = "Alice@Example.com", string password = "Passw0rd1") => new()
    {
        Username = "Alice",
        Email = email,
        Password = password,
        ConfirmPassword = password
    };

    [Fact]
    public void Register_ValidData_CreatesUnconfirmedBuyerWithHashedPassword()
    {
        var result = _auth.Register(Request(), Link);

        Assert.True(result.Success);
        var user = Assert.Single(_users.Users);
        Assert.Equal("alice@example.com", user.Email);      // normalized
        Assert.Equal(Roles.Buyer, user.Role);
        Assert.False(user.EmailConfirmed);
        Assert.NotEqual("Passw0rd1", user.Password);         // never plain text
        Assert.StartsWith("$2", user.Password);               // BCrypt
        Assert.Single(_email.Sent);
        Assert.Contains(_lastToken, _email.Sent[0].Body);
    }

    [Fact]
    public void Register_DuplicateEmail_IgnoringCase_Fails()
    {
        _auth.Register(Request("bob@example.com"), Link);
        var again = _auth.Register(Request("BOB@example.com"), Link);

        Assert.False(again.Success);
        Assert.Equal("EMAIL_EXISTS", again.ErrorCode);
        Assert.Single(_users.Users);
    }

    [Theory]
    [InlineData("short1")]        // too short
    [InlineData("onlyletters")]   // no digit
    [InlineData("12345678")]      // no letter
    public void Register_WeakPassword_Fails(string password)
    {
        var result = _auth.Register(Request(password: password), Link);

        Assert.False(result.Success);
        Assert.Equal("VALIDATION", result.ErrorCode);
        Assert.Empty(_users.Users);
    }

    [Fact]
    public void Login_BeforeEmailConfirmation_IsRejected_ButOnlyWithCorrectPassword()
    {
        _auth.Register(Request(), Link);

        var wrong = _auth.Login("alice@example.com", "WrongPass1");
        var notConfirmed = _auth.Login("alice@example.com", "Passw0rd1");

        Assert.Equal("INVALID_CREDENTIALS", wrong.ErrorCode);
        Assert.Equal("EMAIL_NOT_CONFIRMED", notConfirmed.ErrorCode);
    }

    [Fact]
    public void ConfirmEmail_WithCorrectToken_AllowsLogin()
    {
        _auth.Register(Request(), Link);

        var confirm = _auth.ConfirmEmail("alice@example.com", _lastToken);
        var login = _auth.Login("ALICE@example.com", "Passw0rd1");

        Assert.True(confirm.Success);
        Assert.True(login.Success);
        Assert.Equal("Alice", login.Data!.Username);
    }

    [Fact]
    public void ConfirmEmail_WithWrongToken_Fails()
    {
        _auth.Register(Request(), Link);

        var confirm = _auth.ConfirmEmail("alice@example.com", "not-the-token");

        Assert.False(confirm.Success);
        Assert.False(_users.Users[0].EmailConfirmed);
    }

    [Fact]
    public void Login_LockedAccount_IsRejected()
    {
        _auth.Register(Request(), Link);
        _auth.ConfirmEmail("alice@example.com", _lastToken);
        _users.Users[0].IsLocked = true;

        var login = _auth.Login("alice@example.com", "Passw0rd1");

        Assert.False(login.Success);
        Assert.Equal("LOCKED", login.ErrorCode);
    }
}
