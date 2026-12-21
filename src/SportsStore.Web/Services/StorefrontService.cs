using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SportsStore.Web.Data;
using SportsStore.Web.Infrastructure.Helpers;
using SportsStore.Web.Infrastructure.Options;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class StorefrontService : IStorefrontService
{
    private readonly AppDbContext _db;
    private readonly StoreOptions _store;

    public StorefrontService(AppDbContext db, IOptions<StoreOptions> storeOptions)
    {
        _db = db;
        _store = storeOptions.Value;
    }

    public async Task<HomeViewModel> GetHomeAsync()
    {
        var featuredCategories = await _db.Categories
            .Where(c => c.IsActive && c.ParentCategoryId == null)
            .OrderBy(c => c.Name)
            .Take(8)
            .ToListAsync();

        var activeProducts = await _db.Products
            .Where(p => p.IsActive && p.Category.IsActive)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Variants.Where(v => v.IsActive))
            .Include(p => p.Reviews.Where(r => r.IsApproved))
            .ToListAsync();

        var cards = activeProducts.Select(ToCard).ToList();

        var newest = cards
            .OrderByDescending(c => activeProducts.First(p => p.Id == c.Id).CreatedAtUtc)
            .Take(8)
            .ToList();

        var topRated = cards
            .OrderByDescending(c => c.AverageRating)
            .ThenByDescending(c => c.ReviewCount)
            .Take(4)
            .ToList();

        return new HomeViewModel
        {
            FeaturedCategories = featuredCategories,
            NewestProducts = newest,
            TopRatedProducts = topRated,
            FreeDeliveryThreshold = _store.FreeDeliveryThreshold
        };
    }

    public async Task<ProductListViewModel> GetProductListAsync(
        string? q,
        string? categorySlug,
        int? brandId,
        bool inStockOnly,
        decimal? minPrice,
        decimal? maxPrice,
        GoalTag? goal,
        string sort,
        int page,
        int pageSize = 12)
    {
        var categories = await _db.Categories
            .Where(c => c.IsActive)
            .Include(c => c.ChildCategories)
            .Include(c => c.ParentCategory)
            .OrderBy(c => c.Name)
            .ToListAsync();

        var brands = await _db.Brands
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync();

        Category? currentCategory = null;
        HashSet<int>? categoryIds = null;

        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            currentCategory = categories.FirstOrDefault(c => c.Slug.Equals(categorySlug.Trim(), StringComparison.OrdinalIgnoreCase));
            if (currentCategory is not null)
            {
                categoryIds = new HashSet<int> { currentCategory.Id };
                foreach (var child in currentCategory.ChildCategories.Where(c => c.IsActive))
                {
                    categoryIds.Add(child.Id);
                }
            }
        }

        var query = _db.Products
            .Where(p => p.IsActive && p.Category.IsActive)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Variants.Where(v => v.IsActive))
            .Include(p => p.Reviews.Where(r => r.IsApproved))
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(p => p.Name.Contains(term) || (p.Description != null && p.Description.Contains(term)));
        }

        if (categoryIds is not null)
        {
            query = query.Where(p => categoryIds.Contains(p.CategoryId));
        }

        if (brandId.HasValue)
        {
            query = query.Where(p => p.BrandId == brandId.Value);
        }

        if (goal.HasValue)
        {
            query = query.Where(p => p.GoalTag == goal.Value);
        }

        var list = await query.ToListAsync();

        // Filter by in-stock and effective price in memory so PriceOverride is respected
        if (inStockOnly)
        {
            list = list.Where(p => p.Variants.Any(v => v.IsActive && v.StockQuantity > 0)).ToList();
        }

        if (minPrice.HasValue)
        {
            list = list.Where(p => GetEffectiveMinPrice(p) >= minPrice.Value).ToList();
        }

        if (maxPrice.HasValue)
        {
            list = list.Where(p => GetEffectiveMinPrice(p) <= maxPrice.Value).ToList();
        }

        var sorted = sort switch
        {
            "price_asc" => list.OrderBy(GetEffectiveMinPrice).ToList(),
            "price_desc" => list.OrderByDescending(GetEffectiveMinPrice).ToList(),
            "rating" => list.OrderByDescending(p => p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0).ThenByDescending(p => p.Reviews.Count).ToList(),
            _ => list.OrderByDescending(p => p.CreatedAtUtc).ToList()
        };

        var totalCount = sorted.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var pagedCards = sorted
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToCard)
            .ToList();

        return new ProductListViewModel
        {
            Query = q,
            CategorySlug = categorySlug,
            CurrentCategory = currentCategory,
            BrandId = brandId,
            InStockOnly = inStockOnly,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Goal = goal,
            Sort = sort,
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount,
            Products = pagedCards,
            Categories = categories,
            Brands = brands
        };
    }

    public async Task<ProductDetailsViewModel?> GetProductDetailsAsync(
        string slug,
        string? currentUserId,
        string productAbsoluteUrl)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .ThenInclude(c => c.ParentCategory)
            .Include(p => p.Brand)
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .Include(p => p.Variants.Where(v => v.IsActive).OrderBy(v => v.Id))
            .Include(p => p.Reviews.Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAtUtc))
            .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);

        if (product is null)
        {
            return null;
        }

        var activeVariants = product.Variants.Where(v => v.IsActive).ToList();
        var approvedReviews = product.Reviews.Where(r => r.IsApproved).ToList();
        var avgRating = approvedReviews.Any() ? approvedReviews.Average(r => r.Rating) : 0.0;

        bool canReview = false;
        bool hasAlreadyReviewed = false;
        if (!string.IsNullOrEmpty(currentUserId))
        {
            hasAlreadyReviewed = await _db.Reviews
                .AnyAsync(r => r.ProductId == product.Id && r.UserId == currentUserId);

            if (!hasAlreadyReviewed)
            {
                canReview = await _db.Orders
                    .Where(o => o.UserId == currentUserId && o.Status == OrderStatus.Delivered)
                    .SelectMany(o => o.Items)
                    .AnyAsync(oi => oi.ProductVariant.ProductId == product.Id);
            }
        }

        var relatedEntities = await _db.Products
            .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.Id != product.Id)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Variants.Where(v => v.IsActive))
            .Include(p => p.Reviews.Where(r => r.IsApproved))
            .Take(4)
            .ToListAsync();

        var firstVariant = activeVariants.FirstOrDefault();
        var initialPrice = firstVariant?.PriceOverride ?? product.BasePrice;
        var initialVariantLabel = firstVariant?.VariantLabel ?? "Standard";

        var initialWaUrl = WhatsAppHelper.BuildProductOrderUrl(
            _store.WhatsAppNumber,
            product.Name,
            initialVariantLabel,
            1,
            initialPrice,
            productAbsoluteUrl);

        return new ProductDetailsViewModel
        {
            Product = product,
            ActiveVariants = activeVariants,
            ApprovedReviews = approvedReviews,
            AverageRating = avgRating,
            RelatedProducts = relatedEntities.Select(ToCard).ToList(),
            CanReview = canReview,
            HasAlreadyReviewed = hasAlreadyReviewed,
            InitialWhatsAppUrl = initialWaUrl,
            WhatsAppNumber = _store.WhatsAppNumber
        };
    }

    private static decimal GetEffectiveMinPrice(Product p)
    {
        var active = p.Variants.Where(v => v.IsActive).ToList();
        if (!active.Any()) return p.BasePrice;
        return active.Min(v => v.PriceOverride ?? p.BasePrice);
    }

    private static ProductCardViewModel ToCard(Product p)
    {
        var activeVariants = p.Variants.Where(v => v.IsActive).ToList();
        var displayPrice = activeVariants.Any()
            ? activeVariants.Min(v => v.PriceOverride ?? p.BasePrice)
            : p.BasePrice;
        var totalStock = activeVariants.Sum(v => v.StockQuantity);
        var approved = p.Reviews.Where(r => r.IsApproved).ToList();

        return new ProductCardViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Slug = p.Slug,
            CategoryName = p.Category?.Name ?? "",
            BrandName = p.Brand?.Name,
            DisplayPrice = displayPrice,
            ImagePath = p.PrimaryImagePath,
            AverageRating = approved.Any() ? approved.Average(r => r.Rating) : 0.0,
            ReviewCount = approved.Count,
            IsOutOfStock = totalStock <= 0,
            GoalTag = p.GoalTag
        };
    }
}
