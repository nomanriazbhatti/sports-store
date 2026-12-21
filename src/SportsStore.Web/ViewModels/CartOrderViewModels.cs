using System.ComponentModel.DataAnnotations;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.ViewModels;

public class CartItemViewModel
{
    public int CartItemId { get; set; }
    public int ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSlug { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }
    public bool IsAvailable { get; set; }
    public string? StockWarning { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal FreeDeliveryThreshold { get; set; }
    public bool HasStockIssues => Items.Any(i => !i.IsAvailable || i.Quantity > i.AvailableStock);
    public string WhatsAppOrderUrl { get; set; } = string.Empty;
}

public class CheckoutViewModel
{
    public CartViewModel Cart { get; set; } = new();
    public List<Address> SavedAddresses { get; set; } = new();

    public int? SelectedAddressId { get; set; }
    public bool UseNewAddress { get; set; }

    [StringLength(30)]
    public string NewLabel { get; set; } = "Home";

    [StringLength(100)]
    [Display(Name = "Recipient Name")]
    public string? NewRecipientName { get; set; }

    [RegularExpression(@"^03\d{2}-?\d{7}$", ErrorMessage = "Enter a valid Pakistani mobile number (e.g. 0300-1234567).")]
    [Display(Name = "Phone Number")]
    public string? NewPhoneNumber { get; set; }

    [StringLength(200)]
    [Display(Name = "Address Line 1")]
    public string? NewAddressLine1 { get; set; }

    [StringLength(200)]
    [Display(Name = "Address Line 2")]
    public string? NewAddressLine2 { get; set; }

    [StringLength(80)]
    [Display(Name = "City")]
    public string? NewCity { get; set; }

    [Display(Name = "Province")]
    public Province NewProvince { get; set; } = Province.Punjab;

    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string? NewPostalCode { get; set; }

    [StringLength(500)]
    [Display(Name = "Order Note (Optional)")]
    public string? CustomerNote { get; set; }
}
