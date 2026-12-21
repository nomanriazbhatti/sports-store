using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class ReviewsController : AdminBaseController
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var list = await _reviews.GetAllReviewsForAdminAsync();
        return View(list);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleApproval(int id)
    {
        var ok = await _reviews.ToggleApprovalAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Review visibility updated." : "Review not found.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _reviews.DeleteReviewAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Review deleted." : "Review not found.";
        return RedirectToAction(nameof(Index));
    }
}
