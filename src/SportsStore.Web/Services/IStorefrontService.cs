using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface IStorefrontService
{
    Task<HomeViewModel> GetHomeAsync();
    Task<ProductListViewModel> GetProductListAsync(
        string? q,
        string? categorySlug,
        int? brandId,
        bool inStockOnly,
        decimal? minPrice,
        decimal? maxPrice,
        GoalTag? goal,
        string sort,
        int page,
        int pageSize = 12);
    Task<ProductDetailsViewModel?> GetProductDetailsAsync(string slug, string? currentUserId, string productAbsoluteUrl);
}
