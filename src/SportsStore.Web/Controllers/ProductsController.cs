using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.Services;

namespace SportsStore.Web.Controllers;

[AllowAnonymous]
public class ProductsController : Controller
{
    private readonly IStorefrontService _storefront;

    public ProductsController(IStorefrontService storefront)
    {
        _storefront = storefront;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? category,
        int? brandId,
        bool inStockOnly = false,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        GoalTag? goal = null,
        string sort = "newest",
        int page = 1)
    {
        var model = await _storefront.GetProductListAsync(
            q, category, brandId, inStockOnly, minPrice, maxPrice, goal, sort, page);
        return View(model);
    }

    [HttpGet("/Products/Details/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var productUrl = Url.Action(nameof(Details), "Products", new { slug }, Request.Scheme) ?? string.Empty;
        var model = await _storefront.GetProductDetailsAsync(slug, userId, productUrl);
        if (model is null)
        {
            return NotFound();
        }
        return View(model);
    }
}
