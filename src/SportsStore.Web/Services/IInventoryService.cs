using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface IInventoryService
{
    Task<InventoryListViewModel> GetInventoryAsync(string? search, bool lowStockOnly);
    Task<StockHistoryViewModel?> GetStockHistoryAsync(int variantId);
    Task<(bool Success, string Message)> AdjustStockAsync(int variantId, int quantityChange, string? userId);
}
