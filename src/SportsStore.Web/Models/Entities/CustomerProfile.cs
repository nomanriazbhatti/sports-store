using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Models.Entities;

public class CustomerProfile
{
    public string UserId { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? FavouriteSport { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
