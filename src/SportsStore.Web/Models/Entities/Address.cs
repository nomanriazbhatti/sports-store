using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Models.Entities;

public class Address
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Label { get; set; } = "Home";
    public string RecipientName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public Province Province { get; set; }
    public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
