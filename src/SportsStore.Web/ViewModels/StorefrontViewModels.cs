using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.ViewModels;

public class ProductCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public decimal DisplayPrice { get; set; }
    public string? ImagePath { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsOutOfStock { get; set; }
    public GoalTag? GoalTag { get; set; }
}

public class HomeViewModel
{
    public List<Category> FeaturedCategories { get; set; } = new();
    public List<ProductCardViewModel> NewestProducts { get; set; } = new();
    public List<ProductCardViewModel> TopRatedProducts { get; set; } = new();
    public decimal FreeDeliveryThreshold { get; set; }
}

public class ProductListViewModel
{
    public string? Query { get; set; }
    public string? CategorySlug { get; set; }
    public Category? CurrentCategory { get; set; }
    public int? BrandId { get; set; }
    public bool InStockOnly { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public GoalTag? Goal { get; set; }
    public string Sort { get; set; } = "newest";

    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }

    public List<ProductCardViewModel> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Brand> Brands { get; set; } = new();
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<ProductVariant> ActiveVariants { get; set; } = new();
    public List<Review> ApprovedReviews { get; set; } = new();
    public double AverageRating { get; set; }
    public List<ProductCardViewModel> RelatedProducts { get; set; } = new();
    public bool CanReview { get; set; }
    public bool HasAlreadyReviewed { get; set; }
    public string InitialWhatsAppUrl { get; set; } = string.Empty;
    public string WhatsAppNumber { get; set; } = string.Empty;
}
