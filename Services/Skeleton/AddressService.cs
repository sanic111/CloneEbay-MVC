using System.ComponentModel.DataAnnotations;
using BusinessObjects.Models;
using Repositories;

namespace Services;

public class AddressService : IAddressService
{
    private readonly IAddressRepository _addressRepository;
    public AddressService(IAddressRepository addressRepository) => _addressRepository = addressRepository;

    public List<Address> GetByUser(int userId) => userId > 0 ? _addressRepository.GetByUser(userId) : new();

    private static string? Validate(Address address)
    {
        static bool Valid(string? s, int max) => !string.IsNullOrWhiteSpace(s) && s.Trim().Length <= max;
        if (!Valid(address.FullName, 100)) return "Enter a full name (up to 100 characters).";
        if (!Valid(address.Phone, 20) || address.Phone!.Count(char.IsDigit) < 5 || address.Phone.Any(c => !char.IsDigit(c) && !"+()- .".Contains(c))) return "Enter a valid phone number (up to 20 characters).";
        if (!Valid(address.Street, 100)) return "Enter a street address (up to 100 characters).";
        if (address.Street2?.Trim().Length > 100 || address.PostalCode?.Trim().Length > 20)
            return "Enter a valid second address line and ZIP code.";
        if (!Valid(address.City, 50)) return "Enter a city (up to 50 characters).";
        if (address.State?.Trim().Length > 50) return "State or province must be at most 50 characters.";
        if (!Valid(address.Country, 50)) return "Enter a country or region (up to 50 characters).";
        return ShippingAddressRules.Validate(address);
    }

    public ServiceResult ValidateGuest(string? email, Address address)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
            return ServiceResult.Fail("Enter a valid email address.");
        var error = Validate(address);
        if (error != null) return ServiceResult.Fail(error);
        ShippingAddressRules.Normalize(address);
        return ServiceResult.Ok("Shipping details are ready.");
    }

    private static ServiceResult Result(string? error) => error == null ? ServiceResult.Ok() : ServiceResult.Fail(error);
    public ServiceResult Save(int userId, Address address)
    {
        if (userId <= 0 || address.Id < 0) return ServiceResult.Fail("Invalid address.");
        var error = Validate(address);
        if (error != null) return ServiceResult.Fail(error);
        ShippingAddressRules.Normalize(address);
        address.UserId = userId;
        address.FullName = address.FullName!.Trim();
        address.Phone = address.Phone!.Trim();
        address.Street = address.Street!.Trim();
        address.Street2 = address.Street2?.Trim();
        address.PostalCode = address.PostalCode?.Trim();
        address.City = address.City!.Trim();
        address.State = address.State?.Trim();
        address.Country = address.Country!.Trim();
        return Result(_addressRepository.SaveForUser(userId, address));
    }
    public ServiceResult Delete(int userId, int addressId) => userId > 0 && addressId > 0
        ? Result(_addressRepository.DeleteForUser(userId, addressId)) : ServiceResult.Fail("Invalid address.");
    public ServiceResult SetDefault(int userId, int addressId) => userId > 0 && addressId > 0
        ? Result(_addressRepository.SetDefaultForUser(userId, addressId)) : ServiceResult.Fail("Invalid address.");
}
