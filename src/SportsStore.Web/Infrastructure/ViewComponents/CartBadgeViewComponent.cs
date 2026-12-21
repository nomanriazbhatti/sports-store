using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;

namespace SportsStore.Web.Infrastructure.ViewComponents;

public class CartBadgeViewComponent : ViewComponent
{
    private readonly ICartService _cart;

    public CartBadgeViewComponent(ICartService cart)
    {
        _cart = cart;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        int count = 0;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                count = await _cart.GetCartItemCountAsync(userId);
            }
        }
        return View(count);
    }
}
