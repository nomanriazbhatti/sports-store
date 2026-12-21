using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class BrandsController : AdminBaseController
{
    private readonly IAdminCatalogService _catalog;

    public BrandsController(IAdminCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var brands = await _catalog.GetBrandsAsync();
        return View(brands);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new BrandFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(BrandFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var (success, error) = await _catalog.CreateBrandAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("Form", model);
        }

        TempData["Success"] = "Brand created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _catalog.GetBrandAsync(id);
        if (brand is null) return NotFound();

        return View("Form", new BrandFormViewModel
        {
            Id = brand.Id,
            Name = brand.Name,
            IsActive = brand.IsActive
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(BrandFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var (success, error) = await _catalog.UpdateBrandAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("Form", model);
        }

        TempData["Success"] = "Brand updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, error) = await _catalog.DeleteBrandAsync(id);
        if (!success)
            TempData["Error"] = error;
        else
            TempData["Success"] = "Brand deleted.";

        return RedirectToAction(nameof(Index));
    }
}
