using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Tests;

public class ReviewServiceTests
{
    [Fact]
    public async Task AddReview_RequiresDeliveredOrder_AndAllowsOnlyOncePerProduct()
    {
        using var db = new TestDatabase();
        var (user, v1, _) = await db.SeedBasicCatalogAsync();
        var productId = v1.ProductId;
        var sut = new ReviewService(db.Context);

        // No order yet -> not eligible
        Assert.False(await sut.IsEligibleToReviewAsync(user.Id, productId));
        var denied = await sut.AddReviewAsync(user.Id, new CreateReviewViewModel
        {
            ProductId = productId,
            Slug = "test-bat",
            Rating = 5,
            Title = "Great",
            Comment = "Nice bat"
        });
        Assert.False(denied.Success);

        // Add a Pending order -> still not eligible
        var order = new Order
        {
            OrderNumber = "AF-20261221-REV001",
            UserId = user.Id,
            Status = OrderStatus.Pending,
            SubTotal = 4000m,
            DeliveryFee = 250m,
            TotalAmount = 4250m,
            RecipientName = "Test",
            Phone = "0300-1234567",
            Line1 = "Street 1",
            City = "Lahore",
            Province = Province.Punjab,
            Items =
            [
                new OrderItem
                {
                    ProductVariantId = v1.Id,
                    ProductNameSnapshot = "Test Bat",
                    VariantLabelSnapshot = "Standard",
                    UnitPrice = 4000m,
                    Quantity = 1,
                    LineTotal = 4000m
                }
            ]
        };
        db.Context.Orders.Add(order);
        await db.Context.SaveChangesAsync();
        Assert.False(await sut.IsEligibleToReviewAsync(user.Id, productId));

        // Mark Delivered -> eligible!
        order.Status = OrderStatus.Delivered;
        await db.Context.SaveChangesAsync();
        Assert.True(await sut.IsEligibleToReviewAsync(user.Id, productId));

        var ok = await sut.AddReviewAsync(user.Id, new CreateReviewViewModel
        {
            ProductId = productId,
            Slug = "test-bat",
            Rating = 5,
            Title = "Solid Willow",
            Comment = "Great balance and punch."
        });
        Assert.True(ok.Success);

        // Second review for same product -> rejected
        Assert.False(await sut.IsEligibleToReviewAsync(user.Id, productId));
        var duplicate = await sut.AddReviewAsync(user.Id, new CreateReviewViewModel
        {
            ProductId = productId,
            Slug = "test-bat",
            Rating = 4,
            Title = "Again",
            Comment = "Second try"
        });
        Assert.False(duplicate.Success);
    }
}
