using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;

namespace SportsStore.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ICartService _cart;

    public CartController(ICartService cart)
    {
        _cart = cart;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _cart.GetCartAsync(CurrentUserId);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productVariantId, int quantity = 1)
    {
        var (success, message) = await _cart.AddItemAsync(CurrentUserId, productVariantId, quantity);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        var (success, message) = await _cart.UpdateQuantityAsync(CurrentUserId, cartItemId, quantity);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var removed = await _cart.RemoveItemAsync(CurrentUserId, cartItemId);
        TempData[removed ? "Success" : "Error"] = removed ? "Item removed from cart." : "Item not found.";
        return RedirectToAction(nameof(Index));
    }
}
