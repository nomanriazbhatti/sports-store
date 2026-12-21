using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateReviewViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill in rating (1-5), title, and comment.";
            return RedirectToAction("Details", "Products", new { slug = model.Slug });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, message) = await _reviews.AddReviewAsync(userId, model);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("Details", "Products", new { slug = model.Slug });
    }
}
