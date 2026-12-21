namespace SportsStore.Web.Models.Entities;

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsApproved { get; set; } = true;

    public Product Product { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
