using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;

namespace SportsStore.Tests;

public class DatabaseConstraintTests
{
    [Fact]
    public async Task UniqueIndexes_RejectDuplicateSlugAndSku()
    {
        using var db = new TestDatabase();
        var cat1 = new Category { Name = "Cricket", Slug = "cricket", IsActive = true };
        var cat2 = new Category { Name = "Cricket 2", Slug = "cricket", IsActive = true };
        db.Context.Categories.Add(cat1);
        await db.Context.SaveChangesAsync();

        db.Context.Categories.Add(cat2);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.Context.SaveChangesAsync());
        db.Context.ChangeTracker.Clear();

        var prod = new Product { Name = "Bat", Slug = "bat", CategoryId = cat1.Id, BasePrice = 1000m };
        db.Context.Products.Add(prod);
        await db.Context.SaveChangesAsync();

        db.Context.ProductVariants.Add(new ProductVariant { ProductId = prod.Id, Sku = "DUP-1", VariantLabel = "A", StockQuantity = 1 });
        await db.Context.SaveChangesAsync();

        db.Context.ProductVariants.Add(new ProductVariant { ProductId = prod.Id, Sku = "DUP-1", VariantLabel = "B", StockQuantity = 1 });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.Context.SaveChangesAsync());
    }

    [Fact]
    public async Task ForeignKey_Restrict_PreventsDeletingCategoryWithProducts()
    {
        using var db = new TestDatabase();
        var (_, v1, _) = await db.SeedBasicCatalogAsync();
        var product = await db.Context.Products.FindAsync(v1.ProductId);
        var categoryId = product!.CategoryId;
        db.Context.ChangeTracker.Clear();

        var category = await db.Context.Categories.FindAsync(categoryId);
        db.Context.Categories.Remove(category!);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.Context.SaveChangesAsync());
    }

    [Fact]
    public void EfModelSnapshot_HasNoPendingModelChanges()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=localhost;Database=SnapshotCheck;Trusted_Connection=True;")
            .Options;

        using var ctx = new AppDbContext(options);
        Assert.False(ctx.Database.HasPendingModelChanges());
    }
}
