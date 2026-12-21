using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class InventoryController : AdminBaseController
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, bool lowStockOnly = false)
    {
        var model = await _inventory.GetInventoryAsync(search, lowStockOnly);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Adjust(StockAdjustmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Invalid stock adjustment.";
            return RedirectToAction(nameof(Index));
        }

        var (success, message) = await _inventory.AdjustStockAsync(model.ProductVariantId, model.QuantityChange, CurrentUserId);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> History(int id)
    {
        var model = await _inventory.GetStockHistoryAsync(id);
        if (model is null) return NotFound();
        return View(model);
    }
}
