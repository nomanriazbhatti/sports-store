using System.ComponentModel.DataAnnotations;
using SportsStore.Web.Infrastructure.Helpers;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Tests;

public class ValidationAndHelperTests
{
    private static List<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var ctx = new ValidationContext(model);
        Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void ProductFormViewModel_RejectsNegativeBasePrice()
    {
        var vm = new ProductFormViewModel
        {
            Name = "Bat",
            CategoryId = 1,
            BasePrice = -100m
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(ProductFormViewModel.BasePrice)));
    }

    [Fact]
    public void VariantFormViewModel_RejectsNegativePriceAndStock()
    {
        var vm = new VariantFormViewModel
        {
            ProductId = 1,
            Sku = "SKU-1",
            VariantLabel = "10 kg",
            PriceOverride = -5m,
            StockQuantity = -1
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(VariantFormViewModel.PriceOverride)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(VariantFormViewModel.StockQuantity)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void CreateReviewViewModel_RejectsOutOfRangeRating(int rating)
    {
        var vm = new CreateReviewViewModel
        {
            ProductId = 1,
            Slug = "bat",
            Rating = rating,
            Title = "Title",
            Comment = "Comment"
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateReviewViewModel.Rating)));
    }

    [Fact]
    public void AddressFormViewModel_RejectsInvalidPakistaniPhone()
    {
        var vm = new AddressFormViewModel
        {
            Label = "Home",
            RecipientName = "Ali",
            PhoneNumber = "12345",
            AddressLine1 = "Street 1",
            City = "Lahore",
            Province = Province.Punjab
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(AddressFormViewModel.PhoneNumber)));
    }

    [Fact]
    public void WhatsAppHelper_BuildsEncodedProductAndCartUrls()
    {
        var productUrl = WhatsAppHelper.BuildProductOrderUrl(
            "923006991887",
            "CA Bat & Ball",
            "SH / Light",
            2,
            5000m,
            "https://arenafit.pk/Products/Details/ca-bat");

        Assert.StartsWith("https://wa.me/923006991887?text=", productUrl);
        Assert.Contains("Cash%20on%20Delivery", productUrl);
        Assert.Contains("CA%20Bat%20%26%20Ball", productUrl);

        var cartUrl = WhatsAppHelper.BuildCartOrderUrl(
            "923006991887",
            [("Dumbbell", "10 kg", 1, 8800m)],
            250m,
            9050m);

        Assert.StartsWith("https://wa.me/923006991887?text=", cartUrl);
        Assert.Contains("Rs.%209%2C050", cartUrl);
    }

    [Fact]
    public void PriceHelper_FormatsPakistaniRupees()
    {
        Assert.Equal("Rs. 12,500", PriceHelper.FormatPkr(12500m));
        Assert.Equal("Rs. 250", PriceHelper.FormatPkr(250m));
    }
}
