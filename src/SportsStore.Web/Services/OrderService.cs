using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Services;

public class OrderService : IOrderService
{
    private const string OrderNumberChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.Pending] = [OrderStatus.Confirmed, OrderStatus.Cancelled],
        [OrderStatus.Confirmed] = [OrderStatus.Processing, OrderStatus.Cancelled],
        [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
        [OrderStatus.Shipped] = [OrderStatus.Delivered],
        [OrderStatus.Delivered] = [],
        [OrderStatus.Cancelled] = []
    };

    private readonly AppDbContext _db;
    private readonly ICartService _cartService;

    public OrderService(AppDbContext db, ICartService cartService)
    {
        _db = db;
        _cartService = cartService;
    }

    public async Task<(bool Success, Order? Order, string? Error)> PlaceOrderAsync(
        string userId,
        Address deliveryAddress,
        string? customerNote)
    {
        var strategy = _db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var cart = await _db.Carts
                    .Include(c => c.Items)
                    .ThenInclude(i => i.ProductVariant)
                    .ThenInclude(v => v.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart is null || !cart.Items.Any())
                {
                    await tx.RollbackAsync();
                    return (false, (Order?)null, "Your cart is empty.");
                }

                // Re-validate stock and active flags inside the transaction
                foreach (var item in cart.Items)
                {
                    var v = item.ProductVariant;
                    if (!v.IsActive || !v.Product.IsActive)
                    {
                        await tx.RollbackAsync();
                        return (false, (Order?)null, $"'{v.Product.Name} ({v.VariantLabel})' is no longer available.");
                    }

                    if (v.StockQuantity < item.Quantity)
                    {
                        await tx.RollbackAsync();
                        return (false, (Order?)null,
                            $"Insufficient stock for '{v.Product.Name} ({v.VariantLabel})'. Available: {v.StockQuantity}, requested: {item.Quantity}.");
                    }
                }

                var now = DateTime.UtcNow;
                var lines = cart.Items.Select(i => (
                    UnitPrice: i.ProductVariant.PriceOverride ?? i.ProductVariant.Product.BasePrice,
                    i.Quantity)).ToList();

                var (subTotal, deliveryFee, totalAmount) = _cartService.CalculateTotals(lines);
                var orderNumber = await GenerateUniqueOrderNumberAsync(now);

                var order = new Order
                {
                    OrderNumber = orderNumber,
                    UserId = userId,
                    Status = OrderStatus.Pending,
                    PlacedAtUtc = now,
                    SubTotal = subTotal,
                    DeliveryFee = deliveryFee,
                    TotalAmount = totalAmount,
                    RecipientName = deliveryAddress.RecipientName,
                    Phone = deliveryAddress.PhoneNumber,
                    Line1 = deliveryAddress.AddressLine1,
                    Line2 = deliveryAddress.AddressLine2,
                    City = deliveryAddress.City,
                    Province = deliveryAddress.Province,
                    PostalCode = deliveryAddress.PostalCode,
                    CustomerNote = customerNote?.Trim()
                };

                foreach (var item in cart.Items)
                {
                    var v = item.ProductVariant;
                    var unitPrice = v.PriceOverride ?? v.Product.BasePrice;

                    order.Items.Add(new OrderItem
                    {
                        ProductVariantId = v.Id,
                        ProductNameSnapshot = v.Product.Name,
                        VariantLabelSnapshot = v.VariantLabel,
                        UnitPrice = unitPrice,
                        Quantity = item.Quantity,
                        LineTotal = unitPrice * item.Quantity
                    });

                    v.StockQuantity -= item.Quantity;
                }

                order.Payment = new Payment
                {
                    Method = PaymentMethod.CashOnDelivery,
                    Status = PaymentStatus.Pending,
                    Amount = totalAmount
                };

                order.StatusHistory.Add(new OrderStatusHistory
                {
                    FromStatus = OrderStatus.Pending,
                    ToStatus = OrderStatus.Pending,
                    ChangedAtUtc = now,
                    ChangedByUserId = userId,
                    Note = "Order placed (Cash on Delivery)"
                });

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                foreach (var item in cart.Items)
                {
                    _db.StockMovements.Add(new StockMovement
                    {
                        ProductVariantId = item.ProductVariantId,
                        QuantityChange = -item.Quantity,
                        Reason = StockMovementReason.Sale,
                        OrderId = order.Id,
                        CreatedByUserId = userId,
                        CreatedAtUtc = now
                    });
                }

                _db.CartItems.RemoveRange(cart.Items);
                cart.UpdatedAtUtc = now;

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return (true, order, (string?)null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync();
                return (false, (Order?)null,
                    "Another customer just purchased the last available stock for one of your items. Please review your cart and try again.");
            }
        });
    }

    public async Task<List<Order>> GetCustomerOrdersAsync(string userId)
    {
        return await _db.Orders
            .Include(o => o.Payment)
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.PlacedAtUtc)
            .ToListAsync();
    }

    public async Task<Order?> GetCustomerOrderDetailsAsync(string userId, int orderId)
    {
        return await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(oi => oi.ProductVariant)
            .ThenInclude(v => v.Product)
            .Include(o => o.Payment)
            .Include(o => o.StatusHistory.OrderBy(h => h.ChangedAtUtc))
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
    }

    public async Task<(bool Success, string Message)> CancelCustomerOrderAsync(string userId, int orderId, string? reason)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        if (order is null)
            return (false, "Order not found.");

        if (order.Status != OrderStatus.Pending)
            return (false, "Only Pending orders can be cancelled by the customer.");

        return await UpdateOrderStatusAsync(orderId, OrderStatus.Cancelled, userId, reason ?? "Cancelled by customer");
    }

    public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(
        int orderId,
        OrderStatus newStatus,
        string actorUserId,
        string? note)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(oi => oi.ProductVariant)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
            return (false, "Order not found.");

        if (!AllowedTransitions.TryGetValue(order.Status, out var allowed) || !allowed.Contains(newStatus))
            return (false, $"Invalid status transition from {order.Status} to {newStatus}.");

        var now = DateTime.UtcNow;
        var oldStatus = order.Status;
        order.Status = newStatus;

        if (newStatus == OrderStatus.Cancelled)
        {
            order.CancelledAtUtc = now;
            order.CancellationReason = note?.Trim();

            if (order.Payment is not null)
            {
                order.Payment.Status = PaymentStatus.Cancelled;
            }

            foreach (var item in order.Items)
            {
                item.ProductVariant.StockQuantity += item.Quantity;
                _db.StockMovements.Add(new StockMovement
                {
                    ProductVariantId = item.ProductVariantId,
                    QuantityChange = item.Quantity,
                    Reason = StockMovementReason.Cancellation,
                    OrderId = order.Id,
                    CreatedByUserId = actorUserId,
                    CreatedAtUtc = now
                });
            }
        }
        else if (newStatus == OrderStatus.Delivered && order.Payment is not null)
        {
            order.Payment.Status = PaymentStatus.Paid;
            order.Payment.PaidAtUtc = now;
        }

        _db.OrderStatusHistories.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = oldStatus,
            ToStatus = newStatus,
            ChangedAtUtc = now,
            ChangedByUserId = actorUserId,
            Note = note?.Trim()
        });

        await _db.SaveChangesAsync();
        return (true, $"Order {order.OrderNumber} updated to {newStatus}.");
    }

    public async Task<string> GenerateUniqueOrderNumberAsync(DateTime utcNow)
    {
        var datePart = utcNow.ToString("yyyyMMdd");
        for (int attempt = 0; attempt < 10; attempt++)
        {
            var suffix = GenerateRandomCode(6);
            var candidate = $"AF-{datePart}-{suffix}";
            if (!await _db.Orders.AnyAsync(o => o.OrderNumber == candidate))
            {
                return candidate;
            }
        }

        return $"AF-{datePart}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }

    private static string GenerateRandomCode(int length)
    {
        Span<char> buffer = stackalloc char[length];
        for (int i = 0; i < length; i++)
        {
            buffer[i] = OrderNumberChars[RandomNumberGenerator.GetInt32(OrderNumberChars.Length)];
        }
        return new string(buffer);
    }
}
