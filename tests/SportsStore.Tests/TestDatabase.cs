using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SportsStore.Web.Data;
using SportsStore.Web.Infrastructure.Options;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Tests;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    public AppDbContext Context { get; }
    public IOptions<StoreOptions> StoreOptions { get; }

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();

        StoreOptions = Options.Create(new StoreOptions
        {
            BrandName = "ArenaFit",
            DeliveryFee = 250m,
            FreeDeliveryThreshold = 10000m,
            PhoneDisplay = "0300 6991887",
            PhoneTel = "+923006991887",
            WhatsAppNumber = "923006991887",
            Email = "acaburewala@gmail.com"
        });
    }

    public async Task<(ApplicationUser User, ProductVariant Variant1, ProductVariant Variant2)> SeedBasicCatalogAsync()
    {
        var user = new ApplicationUser
        {
            Id = "user-1",
            UserName = "customer@test.pk",
            Email = "customer@test.pk",
            FullName = "Test Customer",
            IsActive = true
        };
        Context.Users.Add(user);

        var cat = new Category { Name = "Cricket", Slug = "cricket", IsActive = true };
        Context.Categories.Add(cat);
        await Context.SaveChangesAsync();

        var prod1 = new Product
        {
            Name = "Test Bat",
            Slug = "test-bat",
            CategoryId = cat.Id,
            BasePrice = 4000m,
            IsActive = true
        };
        var prod2 = new Product
        {
            Name = "Test Dumbbell",
            Slug = "test-dumbbell",
            CategoryId = cat.Id,
            BasePrice = 6000m,
            IsActive = true
        };
        Context.Products.AddRange(prod1, prod2);
        await Context.SaveChangesAsync();

        var v1 = new ProductVariant
        {
            ProductId = prod1.Id,
            Sku = "SKU-BAT-1",
            VariantLabel = "Standard",
            StockQuantity = 5,
            IsActive = true
        };
        var v2 = new ProductVariant
        {
            ProductId = prod2.Id,
            Sku = "SKU-DB-1",
            VariantLabel = "10 kg",
            PriceOverride = 12000m,
            StockQuantity = 2,
            IsActive = true
        };
        Context.ProductVariants.AddRange(v1, v2);
        await Context.SaveChangesAsync();

        return (user, v1, v2);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
