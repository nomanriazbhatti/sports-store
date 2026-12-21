using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class CategoriesController : AdminBaseController
{
    private readonly IAdminCatalogService _catalog;

    public CategoriesController(IAdminCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await _catalog.GetCategoriesAsync();
        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CategoryFormViewModel
        {
            ParentOptions = await _catalog.GetCategorySelectListAsync()
        };
        return View("Form", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ParentOptions = await _catalog.GetCategorySelectListAsync();
            return View("Form", model);
        }

        var (success, error) = await _catalog.CreateCategoryAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            model.ParentOptions = await _catalog.GetCategorySelectListAsync();
            return View("Form", model);
        }

        TempData["Success"] = "Category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cat = await _catalog.GetCategoryAsync(id);
        if (cat is null) return NotFound();

        var model = new CategoryFormViewModel
        {
            Id = cat.Id,
            Name = cat.Name,
            Slug = cat.Slug,
            Description = cat.Description,
            ParentCategoryId = cat.ParentCategoryId,
            IsActive = cat.IsActive,
            ParentOptions = await _catalog.GetCategorySelectListAsync(excludeCategoryId: cat.Id)
        };
        return View("Form", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ParentOptions = await _catalog.GetCategorySelectListAsync(excludeCategoryId: model.Id);
            return View("Form", model);
        }

        var (success, error) = await _catalog.UpdateCategoryAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            model.ParentOptions = await _catalog.GetCategorySelectListAsync(excludeCategoryId: model.Id);
            return View("Form", model);
        }

        TempData["Success"] = "Category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, error) = await _catalog.DeleteCategoryAsync(id);
        if (!success)
            TempData["Error"] = error;
        else
            TempData["Success"] = "Category deleted.";

        return RedirectToAction(nameof(Index));
    }
}
