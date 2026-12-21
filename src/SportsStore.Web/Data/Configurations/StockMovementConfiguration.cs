using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsStore.Web.Models.Entities;

namespace SportsStore.Web.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasOne(sm => sm.ProductVariant)
            .WithMany(v => v.StockMovements)
            .HasForeignKey(sm => sm.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sm => sm.Order)
            .WithMany()
            .HasForeignKey(sm => sm.OrderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(sm => sm.CreatedByUser)
            .WithMany()
            .HasForeignKey(sm => sm.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
