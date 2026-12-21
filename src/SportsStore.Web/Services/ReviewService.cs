using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;

    public ReviewService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> IsEligibleToReviewAsync(string userId, int productId)
    {
        var alreadyReviewed = await _db.Reviews.AnyAsync(r => r.ProductId == productId && r.UserId == userId);
        if (alreadyReviewed) return false;

        return await _db.Orders
            .Where(o => o.UserId == userId && o.Status == OrderStatus.Delivered)
            .SelectMany(o => o.Items)
            .AnyAsync(oi => oi.ProductVariant.ProductId == productId);
    }

    public async Task<(bool Success, string Message)> AddReviewAsync(string userId, CreateReviewViewModel model)
    {
        if (model.Rating < 1 || model.Rating > 5)
            return (false, "Rating must be between 1 and 5.");

        if (!await IsEligibleToReviewAsync(userId, model.ProductId))
            return (false, "You can only review a product once after receiving a delivered order containing it.");

        _db.Reviews.Add(new Review
        {
            ProductId = model.ProductId,
            UserId = userId,
            Rating = model.Rating,
            Title = model.Title.Trim(),
            Comment = model.Comment.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsApproved = true
        });

        await _db.SaveChangesAsync();
        return (true, "Thank you! Your review has been published.");
    }

    public async Task<List<Review>> GetAllReviewsForAdminAsync()
    {
        return await _db.Reviews
            .Include(r => r.Product)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<bool> ToggleApprovalAsync(int reviewId)
    {
        var review = await _db.Reviews.FindAsync(reviewId);
        if (review is null) return false;

        review.IsApproved = !review.IsApproved;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteReviewAsync(int reviewId)
    {
        var review = await _db.Reviews.FindAsync(reviewId);
        if (review is null) return false;

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return true;
    }
}
