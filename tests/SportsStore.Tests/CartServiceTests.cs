using SportsStore.Web.Services;

namespace SportsStore.Tests;

public class CartServiceTests
{
    [Fact]
    public void CalculateTotals_BelowThreshold_AddsDeliveryFee()
    {
        using var db = new TestDatabase();
        var sut = new CartService(db.Context, db.StoreOptions);

        var (subTotal, deliveryFee, total) = sut.CalculateTotals([(4000m, 2)]);

        Assert.Equal(8000m, subTotal);
        Assert.Equal(250m, deliveryFee);
        Assert.Equal(8250m, total);
    }

    [Fact]
    public void CalculateTotals_AtOrAboveThreshold_FreeDelivery()
    {
        using var db = new TestDatabase();
        var sut = new CartService(db.Context, db.StoreOptions);

        var (subTotal, deliveryFee, total) = sut.CalculateTotals([(5000m, 2)]);

        Assert.Equal(10000m, subTotal);
        Assert.Equal(0m, deliveryFee);
        Assert.Equal(10000m, total);
    }

    [Fact]
    public async Task AddUpdateRemove_EnforcesStockValidation()
    {
        using var db = new TestDatabase();
        var (user, v1, _) = await db.SeedBasicCatalogAsync();
        var sut = new CartService(db.Context, db.StoreOptions);

        // Exceeds stock (5)
        var tooMany = await sut.AddItemAsync(user.Id, v1.Id, 6);
        Assert.False(tooMany.Success);

        // Valid add
        var added = await sut.AddItemAsync(user.Id, v1.Id, 3);
        Assert.True(added.Success);

        var cart = await sut.GetCartAsync(user.Id);
        Assert.Single(cart.Items);
        Assert.Equal(3, cart.Items[0].Quantity);

        // Update exceeding stock
        var badUpdate = await sut.UpdateQuantityAsync(user.Id, cart.Items[0].CartItemId, 10);
        Assert.False(badUpdate.Success);

        // Valid update
        var okUpdate = await sut.UpdateQuantityAsync(user.Id, cart.Items[0].CartItemId, 5);
        Assert.True(okUpdate.Success);

        // Remove
        var removed = await sut.RemoveItemAsync(user.Id, cart.Items[0].CartItemId);
        Assert.True(removed);
        Assert.Equal(0, await sut.GetCartItemCountAsync(user.Id));
    }
}
