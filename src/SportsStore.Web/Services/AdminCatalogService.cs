using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class AdminCatalogService : IAdminCatalogService
{
    private readonly AppDbContext _db;
    private readonly IImageUploadService _imageUpload;

    public AdminCatalogService(AppDbContext db, IImageUploadService imageUpload)
    {
        _db = db;
        _imageUpload = imageUpload;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _db.Categories
            .Include(c => c.ParentCategory)
            .Include(c => c.Products)
            .Include(c => c.ChildCategories)
            .OrderBy(c => c.ParentCategoryId ?? 0)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryAsync(int id)
        => await _db.Categories.FindAsync(id);

    public async Task<List<SelectListItem>> GetCategorySelectListAsync(int? excludeCategoryId = null)
    {
        var categories = await _db.Categories
            .Include(c => c.ParentCategory)
            .Where(c => excludeCategoryId == null || c.Id != excludeCategoryId)
            .OrderBy(c => c.ParentCategory != null ? c.ParentCategory.Name : c.Name)
            .ThenBy(c => c.Name)
            .ToListAsync();

        return categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.ParentCategory is null ? c.Name : $"{c.ParentCategory.Name} -> {c.Name}"
        }).ToList();
    }

    public async Task<(bool Success, string? Error)> CreateCategoryAsync(CategoryFormViewModel model)
    {
        var name = model.Name.Trim();
        var slug = GenerateSlug(string.IsNullOrWhiteSpace(model.Slug) ? name : model.Slug);

        if (await _db.Categories.AnyAsync(c => c.Name == name))
            return (false, "A category with this name already exists.");
        if (await _db.Categories.AnyAsync(c => c.Slug == slug))
            return (false, "A category with this slug already exists.");

        _db.Categories.Add(new Category
        {
            Name = name,
            Slug = slug,
            Description = model.Description?.Trim(),
            ParentCategoryId = model.ParentCategoryId,
            IsActive = model.IsActive
        });
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateCategoryAsync(CategoryFormViewModel model)
    {
        var category = await _db.Categories.FindAsync(model.Id);
        if (category is null) return (false, "Category not found.");

        if (model.ParentCategoryId == model.Id)
            return (false, "A category cannot be its own parent.");

        var name = model.Name.Trim();
        var slug = GenerateSlug(string.IsNullOrWhiteSpace(model.Slug) ? name : model.Slug);

        if (await _db.Categories.AnyAsync(c => c.Id != model.Id && c.Name == name))
            return (false, "Another category with this name already exists.");
        if (await _db.Categories.AnyAsync(c => c.Id != model.Id && c.Slug == slug))
            return (false, "Another category with this slug already exists.");

        category.Name = name;
        category.Slug = slug;
        category.Description = model.Description?.Trim();
        category.ParentCategoryId = model.ParentCategoryId;
        category.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteCategoryAsync(int id)
    {
        var category = await _db.Categories
            .Include(c => c.ChildCategories)
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null) return (false, "Category not found.");
        if (category.ChildCategories.Any())
            return (false, "Cannot delete category because it has child subcategories.");
        if (category.Products.Any())
            return (false, "Cannot delete category because products are assigned to it.");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<List<Brand>> GetBrandsAsync()
    {
        return await _db.Brands
            .Include(b => b.Products)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<Brand?> GetBrandAsync(int id)
        => await _db.Brands.FindAsync(id);

    public async Task<List<SelectListItem>> GetBrandSelectListAsync()
    {
        return await _db.Brands
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name })
            .ToListAsync();
    }

    public async Task<(bool Success, string? Error)> CreateBrandAsync(BrandFormViewModel model)
    {
        var name = model.Name.Trim();
        if (await _db.Brands.AnyAsync(b => b.Name == name))
            return (false, "A brand with this name already exists.");

        _db.Brands.Add(new Brand { Name = name, IsActive = model.IsActive });
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateBrandAsync(BrandFormViewModel model)
    {
        var brand = await _db.Brands.FindAsync(model.Id);
        if (brand is null) return (false, "Brand not found.");

        var name = model.Name.Trim();
        if (await _db.Brands.AnyAsync(b => b.Id != model.Id && b.Name == name))
            return (false, "Another brand with this name already exists.");

        brand.Name = name;
        brand.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteBrandAsync(int id)
    {
        var brand = await _db.Brands.Include(b => b.Products).FirstOrDefaultAsync(b => b.Id == id);
        if (brand is null) return (false, "Brand not found.");
        if (brand.Products.Any())
            return (false, "Cannot delete brand while products are assigned to it. Deactivate it instead.");

        _db.Brands.Remove(brand);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<AdminProductListViewModel> GetProductsAsync(string? search, int page, int pageSize = 12)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Variants)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Variants.Any(v => v.Sku.Contains(term)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var products = await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new AdminProductListViewModel
        {
            Search = search,
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount,
            Products = products
        };
    }

    public async Task<Product?> GetProductForEditAsync(int id)
    {
        return await _db.Products
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .Include(p => p.Variants.OrderBy(v => v.Id))
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<(bool Success, int ProductId, string? Error)> CreateProductAsync(ProductFormViewModel model, string? userId)
    {
        var name = model.Name.Trim();
        var slug = GenerateSlug(string.IsNullOrWhiteSpace(model.Slug) ? name : model.Slug);
        if (await _db.Products.AnyAsync(p => p.Slug == slug))
            slug = $"{slug}-{Guid.NewGuid().ToString("N")[..4]}";

        var sku = string.IsNullOrWhiteSpace(model.InitialSku)
            ? $"AF-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}"
            : model.InitialSku.Trim().ToUpperInvariant();

        if (await _db.ProductVariants.AnyAsync(v => v.Sku == sku))
            return (false, 0, $"SKU '{sku}' already exists.");

        string? primaryImagePath = null;
        if (model.PrimaryImage is not null)
        {
            var upload = await _imageUpload.SaveImageAsync(model.PrimaryImage);
            if (!upload.Success)
                return (false, 0, upload.ErrorMessage);
            primaryImagePath = upload.RelativeUrl;
        }

        var product = new Product
        {
            Name = name,
            Slug = slug,
            Description = model.Description?.Trim(),
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            BasePrice = model.BasePrice,
            PrimaryImagePath = primaryImagePath,
            GoalTag = model.GoalTag,
            IsActive = model.IsActive,
            CreatedAtUtc = DateTime.UtcNow
        };

        var variant = new ProductVariant
        {
            Sku = sku,
            VariantLabel = string.IsNullOrWhiteSpace(model.InitialVariantLabel) ? "Standard" : model.InitialVariantLabel.Trim(),
            StockQuantity = model.InitialStock,
            IsActive = true
        };
        product.Variants.Add(variant);

        if (model.ExtraImages is { Count: > 0 })
        {
            int order = 1;
            foreach (var file in model.ExtraImages)
            {
                var extra = await _imageUpload.SaveImageAsync(file);
                if (!extra.Success)
                    return (false, 0, extra.ErrorMessage);
                product.Images.Add(new ProductImage { ImagePath = extra.RelativeUrl!, SortOrder = order++ });
            }
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        _db.StockMovements.Add(new StockMovement
        {
            ProductVariantId = variant.Id,
            QuantityChange = model.InitialStock,
            Reason = StockMovementReason.InitialStock,
            CreatedByUserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return (true, product.Id, null);
    }

    public async Task<(bool Success, string? Error)> UpdateProductAsync(ProductFormViewModel model)
    {
        var product = await _db.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == model.Id);

        if (product is null) return (false, "Product not found.");

        var name = model.Name.Trim();
        var slug = GenerateSlug(string.IsNullOrWhiteSpace(model.Slug) ? name : model.Slug);
        if (await _db.Products.AnyAsync(p => p.Id != model.Id && p.Slug == slug))
            return (false, "Another product already uses this slug.");

        if (model.PrimaryImage is not null)
        {
            var upload = await _imageUpload.SaveImageAsync(model.PrimaryImage);
            if (!upload.Success)
                return (false, upload.ErrorMessage);

            _imageUpload.DeleteImageIfUploaded(product.PrimaryImagePath);
            product.PrimaryImagePath = upload.RelativeUrl;
        }

        if (model.ExtraImages is { Count: > 0 })
        {
            int nextOrder = product.Images.Any() ? product.Images.Max(i => i.SortOrder) + 1 : 1;
            foreach (var file in model.ExtraImages)
            {
                var extra = await _imageUpload.SaveImageAsync(file);
                if (!extra.Success)
                    return (false, extra.ErrorMessage);
                product.Images.Add(new ProductImage { ImagePath = extra.RelativeUrl!, SortOrder = nextOrder++ });
            }
        }

        product.Name = name;
        product.Slug = slug;
        product.Description = model.Description?.Trim();
        product.CategoryId = model.CategoryId;
        product.BrandId = model.BrandId;
        product.BasePrice = model.BasePrice;
        product.GoalTag = model.GoalTag;
        product.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, bool SoftDeleted, string Message)> DeleteProductAsync(int id)
    {
        var product = await _db.Products
            .Include(p => p.Variants)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null) return (false, false, "Product not found.");

        var variantIds = product.Variants.Select(v => v.Id).ToList();
        var hasOrders = await _db.OrderItems.AnyAsync(oi => variantIds.Contains(oi.ProductVariantId));

        if (hasOrders)
        {
            product.IsActive = false;
            await _db.SaveChangesAsync();
            return (true, true, "Product has existing orders, so it was deactivated (soft deleted) instead of permanently removed.");
        }

        // Also check stock movements before hard delete
        var hasMovements = await _db.StockMovements.AnyAsync(sm => variantIds.Contains(sm.ProductVariantId));
        if (hasMovements)
        {
            product.IsActive = false;
            await _db.SaveChangesAsync();
            return (true, true, "Product has inventory audit history, so it was deactivated (soft deleted).");
        }

        _imageUpload.DeleteImageIfUploaded(product.PrimaryImagePath);
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return (true, false, "Product permanently deleted.");
    }

    public async Task<bool> DeleteExtraImageAsync(int imageId, int productId)
    {
        var img = await _db.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId && i.ProductId == productId);
        if (img is null) return false;

        _imageUpload.DeleteImageIfUploaded(img.ImagePath);
        _db.ProductImages.Remove(img);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<VariantFormViewModel?> GetVariantForEditAsync(int variantId)
    {
        var v = await _db.ProductVariants.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == variantId);
        if (v is null) return null;

        return new VariantFormViewModel
        {
            Id = v.Id,
            ProductId = v.ProductId,
            ProductName = v.Product.Name,
            Sku = v.Sku,
            VariantLabel = v.VariantLabel,
            PriceOverride = v.PriceOverride,
            StockQuantity = v.StockQuantity,
            IsActive = v.IsActive
        };
    }

    public async Task<(bool Success, string? Error)> AddVariantAsync(VariantFormViewModel model, string? userId)
    {
        var sku = model.Sku.Trim().ToUpperInvariant();
        if (await _db.ProductVariants.AnyAsync(v => v.Sku == sku))
            return (false, $"SKU '{sku}' already exists.");

        var variant = new ProductVariant
        {
            ProductId = model.ProductId,
            Sku = sku,
            VariantLabel = model.VariantLabel.Trim(),
            PriceOverride = model.PriceOverride,
            StockQuantity = model.StockQuantity,
            IsActive = model.IsActive
        };

        _db.ProductVariants.Add(variant);
        await _db.SaveChangesAsync();

        _db.StockMovements.Add(new StockMovement
        {
            ProductVariantId = variant.Id,
            QuantityChange = model.StockQuantity,
            Reason = StockMovementReason.InitialStock,
            CreatedByUserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateVariantAsync(VariantFormViewModel model)
    {
        var variant = await _db.ProductVariants.FindAsync(model.Id);
        if (variant is null) return (false, "Variant not found.");

        var sku = model.Sku.Trim().ToUpperInvariant();
        if (await _db.ProductVariants.AnyAsync(v => v.Id != model.Id && v.Sku == sku))
            return (false, $"SKU '{sku}' is already used by another variant.");

        variant.Sku = sku;
        variant.VariantLabel = model.VariantLabel.Trim();
        variant.PriceOverride = model.PriceOverride;
        variant.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string Message)> DeleteVariantAsync(int variantId)
    {
        var variant = await _db.ProductVariants.FindAsync(variantId);
        if (variant is null) return (false, "Variant not found.");

        var siblingCount = await _db.ProductVariants.CountAsync(v => v.ProductId == variant.ProductId);
        if (siblingCount <= 1)
            return (false, "Every product must have at least one variant.");

        var hasRefs = await _db.OrderItems.AnyAsync(oi => oi.ProductVariantId == variantId)
            || await _db.StockMovements.AnyAsync(sm => sm.ProductVariantId == variantId);

        if (hasRefs)
        {
            variant.IsActive = false;
            await _db.SaveChangesAsync();
            return (true, "Variant has order/stock history, so it was deactivated instead of deleted.");
        }

        _db.ProductVariants.Remove(variant);
        await _db.SaveChangesAsync();
        return (true, "Variant deleted.");
    }

    private static string GenerateSlug(string input)
    {
        var lower = input.Trim().ToLowerInvariant();
        var clean = Regex.Replace(lower, @"[^a-z0-9\s-]", string.Empty);
        clean = Regex.Replace(clean, @"\s+", "-").Trim('-');
        return string.IsNullOrEmpty(clean) ? Guid.NewGuid().ToString("N")[..8] : clean;
    }
}
