using System.Globalization;

namespace SportsStore.Web.Infrastructure.Helpers;

public static class PriceHelper
{
    public static string FormatPkr(decimal amount)
    {
        return $"Rs. {amount.ToString("#,##0", CultureInfo.InvariantCulture)}";
    }
}
