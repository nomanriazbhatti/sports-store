using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.Services;

namespace SportsStore.Tests;

public class OrderServiceTests
{
    private static Address SampleAddress(string userId) => new()
    {
        UserId = userId,
        Label = "Home",
        RecipientName = "Ali Raza",
        PhoneNumber = "0300-1234567",
        AddressLine1 = "Street 10, Gulberg",
        City = "Lahore",
        Province = Province.Punjab
    };

    [Fact]
    public async Task PlaceOrder_ReducesStock_WritesStockMovement_AndEmptiesCart()
    {
        using var db = new TestDatabase();
        var (user, v1, _) = await db.SeedBasicCatalogAsync();
        var cartService = new CartService(db.Context, db.StoreOptions);
        var orderService = new OrderService(db.Context, cartService);

        await cartService.AddItemAsync(user.Id, v1.Id, 2);

        var (success, order, error) = await orderService.PlaceOrderAsync(user.Id, SampleAddress(user.Id), "Call before delivery");

        Assert.True(success, error);
        Assert.NotNull(order);
        Assert.Matches(new Regex(@"^AF-\d{8}-[A-Z0-9]{6}$"), order!.OrderNumber);
        Assert.Equal(8000m, order.SubTotal);
        Assert.Equal(250m, order.DeliveryFee);
        Assert.Equal(8250m, order.TotalAmount);
        Assert.Equal(PaymentStatus.Pending, order.Payment!.Status);

        var updatedVariant = await db.Context.ProductVariants.FindAsync(v1.Id);
        Assert.Equal(3, updatedVariant!.StockQuantity);

        var movement = await db.Context.StockMovements.SingleAsync(sm => sm.OrderId == order.Id);
        Assert.Equal(-2, movement.QuantityChange);
        Assert.Equal(StockMovementReason.Sale, movement.Reason);

        Assert.Equal(0, await cartService.GetCartItemCountAsync(user.Id));
    }

    [Fact]
    public async Task PlaceOrder_FailsAtomically_WhenStockInsufficient()
    {
        using var db = new TestDatabase();
        var (user, v1, v2) = await db.SeedBasicCatalogAsync();
        var cartService = new CartService(db.Context, db.StoreOptions);
        var orderService = new OrderService(db.Context, cartService);

        await cartService.AddItemAsync(user.Id, v1.Id, 2);
        await cartService.AddItemAsync(user.Id, v2.Id, 2);

        // Simulate stock dropping on v2 before checkout completes
        v2.StockQuantity = 1;
        await db.Context.SaveChangesAsync();

        var (success, order, error) = await orderService.PlaceOrderAsync(user.Id, SampleAddress(user.Id), null);

        Assert.False(success);
        Assert.Null(order);
        Assert.Contains("Insufficient stock", error);

        // v1 stock must remain untouched (5) and zero orders saved
        Assert.Equal(5, (await db.Context.ProductVariants.FindAsync(v1.Id))!.StockQuantity);
        Assert.Empty(await db.Context.Orders.ToListAsync());
        Assert.Empty(await db.Context.StockMovements.ToListAsync());
    }

    [Fact]
    public async Task CancelOrder_RestoresStock_AndUpdatesPayment()
    {
        using var db = new TestDatabase();
        var (user, v1, _) = await db.SeedBasicCatalogAsync();
        var cartService = new CartService(db.Context, db.StoreOptions);
        var orderService = new OrderService(db.Context, cartService);

        await cartService.AddItemAsync(user.Id, v1.Id, 2);
        var (_, order, _) = await orderService.PlaceOrderAsync(user.Id, SampleAddress(user.Id), null);

        var (cancelled, _) = await orderService.CancelCustomerOrderAsync(user.Id, order!.Id, "Changed mind");
        Assert.True(cancelled);

        var updatedVariant = await db.Context.ProductVariants.FindAsync(v1.Id);
        Assert.Equal(5, updatedVariant!.StockQuantity);

        var updatedOrder = await db.Context.Orders.Include(o => o.Payment).FirstAsync(o => o.Id == order.Id);
        Assert.Equal(OrderStatus.Cancelled, updatedOrder.Status);
        Assert.Equal(PaymentStatus.Cancelled, updatedOrder.Payment!.Status);

        var cancelMove = await db.Context.StockMovements
            .FirstOrDefaultAsync(sm => sm.OrderId == order.Id && sm.Reason == StockMovementReason.Cancellation);
        Assert.NotNull(cancelMove);
        Assert.Equal(2, cancelMove!.QuantityChange);
    }

    [Fact]
    public async Task UpdateOrderStatus_RejectsInvalidTransitions()
    {
        using var db = new TestDatabase();
        var (user, v1, _) = await db.SeedBasicCatalogAsync();
        var cartService = new CartService(db.Context, db.StoreOptions);
        var orderService = new OrderService(db.Context, cartService);

        await cartService.AddItemAsync(user.Id, v1.Id, 1);
        var (_, order, _) = await orderService.PlaceOrderAsync(user.Id, SampleAddress(user.Id), null);

        // Cannot jump Pending -> Delivered directly
        var (ok1, msg1) = await orderService.UpdateOrderStatusAsync(order!.Id, OrderStatus.Delivered, user.Id, null);
        Assert.False(ok1);
        Assert.Contains("Invalid status transition", msg1);

        // Valid chain: Pending -> Confirmed -> Processing -> Shipped -> Delivered
        Assert.True((await orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Confirmed, user.Id, null)).Success);
        Assert.True((await orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Processing, user.Id, null)).Success);
        Assert.True((await orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Shipped, user.Id, null)).Success);
        Assert.True((await orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Delivered, user.Id, null)).Success);

        var delivered = await db.Context.Orders.Include(o => o.Payment).FirstAsync(o => o.Id == order.Id);
        Assert.Equal(PaymentStatus.Paid, delivered.Payment!.Status);
        Assert.NotNull(delivered.Payment.PaidAtUtc);

        // Cannot cancel after Delivered
        var (okCancel, _) = await orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Cancelled, user.Id, null);
        Assert.False(okCancel);
    }
}
