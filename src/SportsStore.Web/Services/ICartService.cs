using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface ICartService
{
    Task<CartViewModel> GetCartAsync(string userId);
    Task<int> GetCartItemCountAsync(string userId);
    Task<(bool Success, string Message)> AddItemAsync(string userId, int productVariantId, int quantity);
    Task<(bool Success, string Message)> UpdateQuantityAsync(string userId, int cartItemId, int quantity);
    Task<bool> RemoveItemAsync(string userId, int cartItemId);
    (decimal SubTotal, decimal DeliveryFee, decimal TotalAmount) CalculateTotals(IEnumerable<(decimal UnitPrice, int Quantity)> lines);
}
