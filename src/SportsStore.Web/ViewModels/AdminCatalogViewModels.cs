using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.ViewModels;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Slug { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Parent Category")]
    public int? ParentCategoryId { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> ParentOptions { get; set; } = new();
}

public class BrandFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class AdminProductListViewModel
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public List<Product> Products { get; set; } = new();
}

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(180)]
    public string? Slug { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Brand")]
    public int? BrandId { get; set; }

    [Required]
    [Range(0, 10_000_000, ErrorMessage = "Base price must be 0 or greater.")]
    [Display(Name = "Base Price (PKR)")]
    public decimal BasePrice { get; set; }

    [Display(Name = "Goal Tag")]
    public GoalTag? GoalTag { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public string? ExistingPrimaryImagePath { get; set; }

    [Display(Name = "Primary Image (.jpg, .png, .webp, max 2MB)")]
    public IFormFile? PrimaryImage { get; set; }

    [Display(Name = "Extra Gallery Images")]
    public List<IFormFile>? ExtraImages { get; set; }

    // Initial variant fields when creating a new product
    [StringLength(80)]
    [Display(Name = "Initial Variant Label")]
    public string InitialVariantLabel { get; set; } = "Standard";

    [StringLength(40)]
    [Display(Name = "Initial SKU")]
    public string? InitialSku { get; set; }

    [Range(0, 100_000, ErrorMessage = "Initial stock must be 0 or greater.")]
    [Display(Name = "Initial Stock")]
    public int InitialStock { get; set; }

    public List<ProductImage> ExistingImages { get; set; } = new();
    public List<ProductVariant> Variants { get; set; } = new();
    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public List<SelectListItem> BrandOptions { get; set; } = new();
}

public class VariantFormViewModel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    [Display(Name = "SKU")]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Variant Label")]
    public string VariantLabel { get; set; } = "Standard";

    [Range(0, 10_000_000, ErrorMessage = "Price override must be 0 or greater.")]
    [Display(Name = "Price Override (PKR, optional)")]
    public decimal? PriceOverride { get; set; }

    [Range(0, 100_000, ErrorMessage = "Stock must be 0 or greater.")]
    [Display(Name = "Initial Stock")]
    public int StockQuantity { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class InventoryListViewModel
{
    public string? Search { get; set; }
    public bool LowStockOnly { get; set; }
    public List<ProductVariant> Variants { get; set; } = new();
}

public class StockAdjustmentViewModel
{
    [Required]
    public int ProductVariantId { get; set; }

    [Required]
    public int QuantityChange { get; set; }
}

public class StockHistoryViewModel
{
    public ProductVariant Variant { get; set; } = null!;
    public List<StockMovement> Movements { get; set; } = new();
}
