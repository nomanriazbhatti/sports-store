using System.Text;

namespace SportsStore.Web.Infrastructure.Helpers;

public static class WhatsAppHelper
{
    public static string BuildProductOrderUrl(
        string whatsAppNumber,
        string productName,
        string variantLabel,
        int quantity,
        decimal unitPrice,
        string productUrl)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Assalam-o-Alaikum ArenaFit! I would like to order:");
        sb.AppendLine($"Product: {productName}");
        sb.AppendLine($"Variant: {variantLabel}");
        sb.AppendLine($"Quantity: {quantity}");
        sb.AppendLine($"Price: {PriceHelper.FormatPkr(unitPrice * quantity)} ({PriceHelper.FormatPkr(unitPrice)} each)");
        sb.AppendLine("Payment: Cash on Delivery");
        sb.Append($"Link: {productUrl}");

        return BuildUrl(whatsAppNumber, sb.ToString());
    }

    public static string BuildCartOrderUrl(
        string whatsAppNumber,
        IEnumerable<(string ProductName, string VariantLabel, int Quantity, decimal LineTotal)> items,
        decimal deliveryFee,
        decimal total)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Assalam-o-Alaikum ArenaFit! I would like to order my cart:");
        foreach (var item in items)
        {
            sb.AppendLine($"- {item.ProductName} ({item.VariantLabel}) x{item.Quantity} = {PriceHelper.FormatPkr(item.LineTotal)}");
        }
        sb.AppendLine($"Delivery Fee: {(deliveryFee == 0 ? "FREE" : PriceHelper.FormatPkr(deliveryFee))}");
        sb.AppendLine($"Total: {PriceHelper.FormatPkr(total)}");
        sb.Append("Payment: Cash on Delivery");

        return BuildUrl(whatsAppNumber, sb.ToString());
    }

    public static string BuildUrl(string whatsAppNumber, string message)
    {
        var cleanNumber = new string(whatsAppNumber.Where(char.IsDigit).ToArray());
        return $"https://wa.me/{cleanNumber}?text={Uri.EscapeDataString(message)}";
    }
}
