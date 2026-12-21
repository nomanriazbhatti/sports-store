using Microsoft.AspNetCore.Mvc.Rendering;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface IAdminCatalogService
{
    // Categories
    Task<List<Category>> GetCategoriesAsync();
    Task<Category?> GetCategoryAsync(int id);
    Task<List<SelectListItem>> GetCategorySelectListAsync(int? excludeCategoryId = null);
    Task<(bool Success, string? Error)> CreateCategoryAsync(CategoryFormViewModel model);
    Task<(bool Success, string? Error)> UpdateCategoryAsync(CategoryFormViewModel model);
    Task<(bool Success, string? Error)> DeleteCategoryAsync(int id);

    // Brands
    Task<List<Brand>> GetBrandsAsync();
    Task<Brand?> GetBrandAsync(int id);
    Task<List<SelectListItem>> GetBrandSelectListAsync();
    Task<(bool Success, string? Error)> CreateBrandAsync(BrandFormViewModel model);
    Task<(bool Success, string? Error)> UpdateBrandAsync(BrandFormViewModel model);
    Task<(bool Success, string? Error)> DeleteBrandAsync(int id);

    // Products & Variants
    Task<AdminProductListViewModel> GetProductsAsync(string? search, int page, int pageSize = 12);
    Task<Product?> GetProductForEditAsync(int id);
    Task<(bool Success, int ProductId, string? Error)> CreateProductAsync(ProductFormViewModel model, string? userId);
    Task<(bool Success, string? Error)> UpdateProductAsync(ProductFormViewModel model);
    Task<(bool Success, bool SoftDeleted, string Message)> DeleteProductAsync(int id);
    Task<bool> DeleteExtraImageAsync(int imageId, int productId);

    Task<VariantFormViewModel?> GetVariantForEditAsync(int variantId);
    Task<(bool Success, string? Error)> AddVariantAsync(VariantFormViewModel model, string? userId);
    Task<(bool Success, string? Error)> UpdateVariantAsync(VariantFormViewModel model);
    Task<(bool Success, string Message)> DeleteVariantAsync(int variantId);
}
