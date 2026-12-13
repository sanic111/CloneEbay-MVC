namespace BusinessObjects.Models;

/// <summary>Table [Address]. Owner: Member 3. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Address
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Street { get; set; }
    public string? Street2 { get; set; }
    public string? PostalCode { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public bool? IsDefault { get; set; }
}
