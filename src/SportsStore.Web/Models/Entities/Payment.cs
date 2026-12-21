using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Models.Entities;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public PaymentMethod Method { get; set; } = PaymentMethod.CashOnDelivery;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    public Order Order { get; set; } = null!;
}
