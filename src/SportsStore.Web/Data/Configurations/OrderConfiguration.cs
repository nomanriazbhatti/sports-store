using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsStore.Web.Models.Entities;

namespace SportsStore.Web.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(o => o.OrderNumber)
            .IsUnique();

        builder.Property(o => o.SubTotal)
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.DeliveryFee)
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.RecipientName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.Line1)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(o => o.Line2)
            .HasMaxLength(200);

        builder.Property(o => o.City)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(o => o.PostalCode)
            .HasMaxLength(20);

        builder.Property(o => o.CustomerNote)
            .HasMaxLength(500);

        builder.Property(o => o.CancellationReason)
            .HasMaxLength(500);

        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
