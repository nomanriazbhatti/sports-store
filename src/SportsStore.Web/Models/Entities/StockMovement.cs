using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Models.Entities;

public class StockMovement
{
    public int Id { get; set; }
    public int ProductVariantId { get; set; }
    public int QuantityChange { get; set; }
    public StockMovementReason Reason { get; set; }
    public int? OrderId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }

    public ProductVariant ProductVariant { get; set; } = null!;
    public Order? Order { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
}
