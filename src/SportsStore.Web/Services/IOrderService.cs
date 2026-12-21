using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Services;

public interface IOrderService
{
    Task<(bool Success, Order? Order, string? Error)> PlaceOrderAsync(string userId, Address deliveryAddress, string? customerNote);
    Task<List<Order>> GetCustomerOrdersAsync(string userId);
    Task<Order?> GetCustomerOrderDetailsAsync(string userId, int orderId);
    Task<(bool Success, string Message)> CancelCustomerOrderAsync(string userId, int orderId, string? reason);
    Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, string actorUserId, string? note);
    Task<string> GenerateUniqueOrderNumberAsync(DateTime utcNow);
}
