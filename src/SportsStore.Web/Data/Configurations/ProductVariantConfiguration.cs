using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsStore.Web.Models.Entities;

namespace SportsStore.Web.Data.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ProductVariant_PriceOverride_NonNegative", "PriceOverride IS NULL OR PriceOverride >= 0");
            t.HasCheckConstraint("CK_ProductVariant_StockQuantity_NonNegative", "StockQuantity >= 0");
        });

        builder.Property(v => v.Sku)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(v => v.Sku)
            .IsUnique();

        builder.Property(v => v.VariantLabel)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(v => v.PriceOverride)
            .HasColumnType("decimal(18,2)");

        builder.Property(v => v.RowVersion)
            .IsRowVersion();

        builder.HasOne(v => v.Product)
            .WithMany(p => p.Variants)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
