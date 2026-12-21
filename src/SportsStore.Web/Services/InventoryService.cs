using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<InventoryListViewModel> GetInventoryAsync(string? search, bool lowStockOnly)
    {
        var query = _db.ProductVariants
            .Include(v => v.Product)
            .ThenInclude(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(v => v.Sku.Contains(term) || v.Product.Name.Contains(term) || v.VariantLabel.Contains(term));
        }

        if (lowStockOnly)
        {
            query = query.Where(v => v.StockQuantity <= 5);
        }

        var variants = await query
            .OrderBy(v => v.StockQuantity)
            .ThenBy(v => v.Product.Name)
            .ToListAsync();

        return new InventoryListViewModel
        {
            Search = search,
            LowStockOnly = lowStockOnly,
            Variants = variants
        };
    }

    public async Task<StockHistoryViewModel?> GetStockHistoryAsync(int variantId)
    {
        var variant = await _db.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == variantId);

        if (variant is null) return null;

        var movements = await _db.StockMovements
            .Include(sm => sm.CreatedByUser)
            .Include(sm => sm.Order)
            .Where(sm => sm.ProductVariantId == variantId)
            .OrderByDescending(sm => sm.CreatedAtUtc)
            .ToListAsync();

        return new StockHistoryViewModel
        {
            Variant = variant,
            Movements = movements
        };
    }

    public async Task<(bool Success, string Message)> AdjustStockAsync(int variantId, int quantityChange, string? userId)
    {
        if (quantityChange == 0)
            return (false, "Quantity change cannot be zero.");

        var variant = await _db.ProductVariants.Include(v => v.Product).FirstOrDefaultAsync(v => v.Id == variantId);
        if (variant is null)
            return (false, "Variant not found.");

        var newStock = variant.StockQuantity + quantityChange;
        if (newStock < 0)
            return (false, $"Cannot reduce stock below 0 (current stock: {variant.StockQuantity}).");

        variant.StockQuantity = newStock;
        _db.StockMovements.Add(new StockMovement
        {
            ProductVariantId = variantId,
            QuantityChange = quantityChange,
            Reason = StockMovementReason.ManualAdjustment,
            CreatedByUserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return (true, $"Stock for {variant.Product.Name} ({variant.VariantLabel}) updated to {newStock}.");
    }
}
