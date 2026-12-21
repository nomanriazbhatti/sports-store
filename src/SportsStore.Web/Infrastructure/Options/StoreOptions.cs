namespace SportsStore.Web.Infrastructure.Options;

public class StoreOptions
{
    public const string SectionName = "Store";

    public string BrandName { get; set; } = "ArenaFit";
    public decimal DeliveryFee { get; set; } = 250m;
    public decimal FreeDeliveryThreshold { get; set; } = 10000m;
    public string PhoneDisplay { get; set; } = "0300 6991887";
    public string PhoneTel { get; set; } = "+923006991887";
    public string WhatsAppNumber { get; set; } = "923006991887";
    public string Email { get; set; } = "acaburewala@gmail.com";
}
