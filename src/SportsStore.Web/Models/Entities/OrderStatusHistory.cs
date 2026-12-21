using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Models.Entities;

public class OrderStatusHistory
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public OrderStatus FromStatus { get; set; }
    public OrderStatus ToStatus { get; set; }
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    public string? ChangedByUserId { get; set; }
    public string? Note { get; set; }

    public Order Order { get; set; } = null!;
    public ApplicationUser? ChangedByUser { get; set; }
}
