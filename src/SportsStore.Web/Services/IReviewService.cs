using SportsStore.Web.Models.Entities;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface IReviewService
{
    Task<bool> IsEligibleToReviewAsync(string userId, int productId);
    Task<(bool Success, string Message)> AddReviewAsync(string userId, CreateReviewViewModel model);
    Task<List<Review>> GetAllReviewsForAdminAsync();
    Task<bool> ToggleApprovalAsync(int reviewId);
    Task<bool> DeleteReviewAsync(int reviewId);
}
