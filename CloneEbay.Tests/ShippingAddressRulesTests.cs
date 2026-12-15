using BusinessObjects.Models;
using Services;
using Xunit;

namespace CloneEbay.Tests;

public class ShippingAddressRulesTests
{
    private static Address Vietnam() => new()
    {
        Country = "Vietnam",
        State = "Hà Nội",
        City = "Phường Cầu Giấy",
        PostalCode = "11314",
        Phone = "+84 912345678"
    };

    [Fact]
    public void FullVietnamDataMustBeInstalled()
    {
        var data = ShippingAddressRules.Data;
        Assert.True(data.VietnamReady, "Run scripts/Import-VietnamAddresses.ps1 and rebuild first.");
        Assert.Equal(34, data.VietnamWards.Count);
        Assert.Equal(3321, data.VietnamWards.Values.Sum(w => w.Length));
        foreach (var (province, wards) in data.VietnamWards)
            foreach (var ward in wards)
                Assert.Matches("^[0-9]{5}$", ShippingAddressRules.SuggestedPostalCode(province, ward)!);
        Assert.Equal("11314", ShippingAddressRules.SuggestedPostalCode("Hà Nội", "Phường Cầu Giấy"));
    }

    [Fact]
    public void ValidVietnamAddress() => Assert.Null(ShippingAddressRules.Validate(Vietnam()));

    [Fact]
    public void RejectsWrongProvinceAndWardCombination()
    {
        var a = Vietnam(); a.State = "Đà Nẵng";
        Assert.NotNull(ShippingAddressRules.Validate(a));
        a.State = "Hà Nội"; a.City = "Not a ward";
        Assert.NotNull(ShippingAddressRules.Validate(a));
    }

    [Fact]
    public void PostalCodeIsSuggestedButCanBeEdited()
    {
        var a = Vietnam(); a.PostalCode = "10000";
        Assert.Null(ShippingAddressRules.Validate(a));
        a.PostalCode = "123456"; Assert.NotNull(ShippingAddressRules.Validate(a));
    }

    [Theory]
    [InlineData("United States", "California", "San Jose", "95134", "+1 4085550123")]
    [InlineData("Canada", "Ontario", "Toronto", "M5V 2T6", "+1 4165550123")]
    [InlineData("United Kingdom", "", "London", "SW1A 1AA", "+44 7911123456")]
    [InlineData("Australia", "Victoria", "Melbourne", "3000", "+61 412345678")]
    [InlineData("Japan", "Tokyo", "Chiyoda", "100-0001", "+81 9012345678")]
    [InlineData("South Korea", "Seoul", "Jongno-gu", "04524", "+82 1012345678")]
    [InlineData("Singapore", "", "Singapore", "238801", "+65 81234567")]
    public void SupportsCountryFormats(string country, string state, string city, string zip, string phone)
        => Assert.Null(ShippingAddressRules.Validate(new Address { Country = country, State = state, City = city, PostalCode = zip, Phone = phone }));

    [Theory]
    [InlineData("+84 0912345678", "+84 912345678")]
    [InlineData("+44 07911123456", "+44 7911123456")]
    [InlineData("+61 0412345678", "+61 412345678")]
    [InlineData("+81 09012345678", "+81 9012345678")]
    [InlineData("+82 01012345678", "+82 1012345678")]
    [InlineData("+1 (408) 555-0123", "+1 4085550123")]
    public void NormalizesPhone(string input, string expected)
        => Assert.Equal(expected, ShippingAddressRules.NormalizePhone(input));

    [Theory]
    [InlineData("+84 123")]
    [InlineData("+1 1234567890")]
    [InlineData("+65 12345678")]
    [InlineData("123456789")]
    public void RejectsInvalidPhone(string phone) => Assert.Null(ShippingAddressRules.NormalizePhone(phone));
}
