using BusinessObjects.Helpers;
using Services.Security;
using Services.Validation;
using Xunit;

namespace CloneEbay.Tests;

public class ImageHelperTests
{
    [Fact]
    public void Parse_SemicolonSeparated()
    {
        var list = ImageHelper.Parse("https://a/1.jpg;https://a/2.jpg");
        Assert.Equal(new[] { "https://a/1.jpg", "https://a/2.jpg" }, list);
    }

    [Fact]
    public void Parse_JsonArray()
    {
        var list = ImageHelper.Parse("[\"https://a/1.jpg\", \"/img/2.png\"]");
        Assert.Equal(new[] { "https://a/1.jpg", "/img/2.png" }, list);
    }

    [Fact]
    public void Parse_DropsDangerousUrls()
    {
        var list = ImageHelper.Parse("javascript:alert(1);data:text/html,x;https://a/ok.jpg");
        Assert.Equal(new[] { "https://a/ok.jpg" }, list);
    }

    [Fact]
    public void First_OfEmptyValue_IsPlaceholder()
    {
        Assert.Equal(ImageHelper.Placeholder, ImageHelper.First(null));
        Assert.Equal(ImageHelper.Placeholder, ImageHelper.First("   "));
    }
}

public class ValidationHelperTests
{
    [Theory]
    [InlineData("user@example.com", true)]
    [InlineData("user@", false)]
    [InlineData("not an email", false)]
    [InlineData("", false)]
    public void IsValidEmail(string email, bool expected)
    {
        Assert.Equal(expected, ValidationHelper.IsValidEmail(email));
    }

    [Fact]
    public void Password_RequiresLetterAndDigit()
    {
        Assert.Null(ValidationHelper.Password("Passw0rd1"));
        Assert.NotNull(ValidationHelper.Password("password"));
        Assert.NotNull(ValidationHelper.Password("1234567890"));
    }
}

public class PasswordHasherTests
{
    [Fact]
    public void HashAndVerify()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("Passw0rd1");

        Assert.True(hasher.Verify("Passw0rd1", hash));
        Assert.False(hasher.Verify("Passw0rd2", hash));
        Assert.False(hasher.Verify("Passw0rd1", "plain-text-not-a-hash"));
    }
}
