using System.Text.Json;
using System.Text.RegularExpressions;
using BusinessObjects.Models;

namespace Services;

public static class ShippingAddressRules
{
    public sealed record CountryRule(string Code, string Name, string DialCode, string RegionLabel,
        string CityLabel, string PostalPattern, string PostalExample, string[] Regions);
    public sealed record AddressData(CountryRule[] Countries, Dictionary<string, string[]> VietnamWards,
        Dictionary<string, Dictionary<string, string>> VietnamPostalCodes, string VietnamWardSource)
    {
        public bool VietnamReady => VietnamWards.Count == 34 && VietnamWards.Values.Sum(w => w.Length) == 3321
            && VietnamPostalCodes.Count == 34 && VietnamPostalCodes.Values.Sum(w => w.Count) == 3321;
    }

    public static AddressData Data { get; } = Load();

    private static AddressData Load()
    {
        using var stream = typeof(ShippingAddressRules).Assembly
            .GetManifestResourceStream("CloneEbay.ShippingAddressData.json")
            ?? throw new InvalidOperationException("Shipping address data is missing.");
        return JsonSerializer.Deserialize<AddressData>(stream, new JsonSerializerOptions
        { PropertyNameCaseInsensitive = true }) ?? throw new InvalidOperationException("Invalid shipping address data.");
    }

    public static string? SuggestedPostalCode(string? province, string? ward)
        => province != null && ward != null && Data.VietnamPostalCodes.TryGetValue(province, out var wards)
            && wards.TryGetValue(ward, out var postal) ? postal : null;

    // Only format checks; no claim that a phone number is assigned or an address deliverable.
    public static string? NormalizePhone(string? value)
    {
        var phone = Regex.Replace(value?.Trim() ?? "", "[ ()\\-.]", "");
        var prefix = Data.Countries.Select(c => c.DialCode).Distinct().OrderByDescending(c => c.Length)
            .FirstOrDefault(c => phone.StartsWith(c, StringComparison.Ordinal));
        if (prefix == null) return null;
        var digits = phone[prefix.Length..];
        if (prefix is "+84" or "+44" or "+61" or "+81" or "+82")
            if (digits.StartsWith('0')) digits = digits[1..];
        var pattern = prefix switch
        {
            "+84" => @"^[1-9][0-9]{8,9}$",
            "+1" => @"^[2-9][0-9]{9}$",
            "+44" => @"^[1-9][0-9]{8,9}$",
            "+61" => @"^[1-9][0-9]{8}$",
            "+81" => @"^[1-9][0-9]{8,9}$",
            "+82" => @"^[1-9][0-9]{7,9}$",
            "+65" => @"^[3689][0-9]{7}$",
            _ => @"^[0-9]{4,14}$"
        };
        return Regex.IsMatch(digits, pattern, RegexOptions.CultureInvariant) && Regex.IsMatch(prefix + digits, @"^\+[1-9][0-9]{4,14}$")
            ? prefix + " " + digits : null;
    }

    public static string? Validate(Address a)
    {
        var rule = Data.Countries.FirstOrDefault(c => c.Name == a.Country?.Trim());
        if (rule == null) return "Select a supported country or region.";
        var region = a.State?.Trim() ?? "";
        var city = a.City?.Trim() ?? "";
        if (rule.Regions.Length > 0 && !rule.Regions.Contains(region)) return $"Select a valid {rule.RegionLabel}.";
        if (rule.Code == "VN")
        {
            if (!Data.VietnamReady) return "Vietnam address data is not installed. Please contact the administrator.";
            if (!Data.VietnamWards.TryGetValue(region, out var wards) || !wards.Contains(city))
                return "Select a ward or commune belonging to the selected province.";
        }
        if (rule.Code == "SG" && city != "Singapore") return "Select Singapore as the city.";
        if (!Regex.IsMatch(a.PostalCode?.Trim() ?? "", rule.PostalPattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            return $"Enter a valid postal code (for example {rule.PostalExample}).";
        if (NormalizePhone(a.Phone) == null) return "Enter a valid international phone number with country code.";
        return null;
    }

    public static void Normalize(Address a)
    {
        a.Phone = NormalizePhone(a.Phone);
        a.PostalCode = a.PostalCode?.Trim().ToUpperInvariant();
    }
}
