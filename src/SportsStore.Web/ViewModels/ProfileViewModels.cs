using System.ComponentModel.DataAnnotations;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.ViewModels;

public class ProfileViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^03\d{2}-?\d{7}$", ErrorMessage = "Enter a valid Pakistani mobile number (e.g. 0300-1234567).")]
    [Display(Name = "Mobile Number")]
    public string? PhoneNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    public Gender? Gender { get; set; }

    [StringLength(50)]
    [Display(Name = "Favourite Sport")]
    public string? FavouriteSport { get; set; }

    public List<Address> Addresses { get; set; } = new();
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm New Password")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class AddressFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Label { get; set; } = "Home";

    [Required]
    [StringLength(100)]
    [Display(Name = "Recipient Name")]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^03\d{2}-?\d{7}$", ErrorMessage = "Enter a valid Pakistani mobile number (e.g. 0300-1234567).")]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    [Display(Name = "Address Line 1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Address Line 2 (Optional)")]
    public string? AddressLine2 { get; set; }

    [Required]
    [StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Required]
    public Province Province { get; set; } = Province.Punjab;

    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string? PostalCode { get; set; }

    [Display(Name = "Set as default delivery address")]
    public bool IsDefault { get; set; }
}
