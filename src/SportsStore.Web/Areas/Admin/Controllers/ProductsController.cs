using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class ProductsController : AdminBaseController
{
    private readonly IAdminCatalogService _catalog;

    public ProductsController(IAdminCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var model = await _catalog.GetProductsAsync(search, page);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel
        {
            CategoryOptions = await _catalog.GetCategorySelectListAsync(),
            BrandOptions = await _catalog.GetBrandSelectListAsync()
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(model);
            return View(model);
        }

        var (success, productId, error) = await _catalog.CreateProductAsync(model, CurrentUserId);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            await PopulateSelectListsAsync(model);
            return View(model);
        }

        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _catalog.GetProductForEditAsync(id);
        if (product is null) return NotFound();

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            BasePrice = product.BasePrice,
            GoalTag = product.GoalTag,
            IsActive = product.IsActive,
            ExistingPrimaryImagePath = product.PrimaryImagePath,
            ExistingImages = product.Images.ToList(),
            Variants = product.Variants.ToList()
        };
        await PopulateSelectListsAsync(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var existing = await _catalog.GetProductForEditAsync(model.Id);
            if (existing is not null)
            {
                model.ExistingPrimaryImagePath = existing.PrimaryImagePath;
                model.ExistingImages = existing.Images.ToList();
                model.Variants = existing.Variants.ToList();
            }
            await PopulateSelectListsAsync(model);
            return View(model);
        }

        var (success, error) = await _catalog.UpdateProductAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            var existing = await _catalog.GetProductForEditAsync(model.Id);
            if (existing is not null)
            {
                model.ExistingPrimaryImagePath = existing.PrimaryImagePath;
                model.ExistingImages = existing.Images.ToList();
                model.Variants = existing.Variants.ToList();
            }
            await PopulateSelectListsAsync(model);
            return View(model);
        }

        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Edit), new { id = model.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, _, message) = await _catalog.DeleteProductAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteImage(int imageId, int productId)
    {
        await _catalog.DeleteExtraImageAsync(imageId, productId);
        TempData["Success"] = "Gallery image removed.";
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    [HttpGet]
    public async Task<IActionResult> AddVariant(int productId)
    {
        var product = await _catalog.GetProductForEditAsync(productId);
        if (product is null) return NotFound();

        return View("VariantForm", new VariantFormViewModel
        {
            ProductId = productId,
            ProductName = product.Name
        });
    }

    [HttpPost]
    public async Task<IActionResult> AddVariant(VariantFormViewModel model)
    {
        if (!ModelState.IsValid) return View("VariantForm", model);

        var (success, error) = await _catalog.AddVariantAsync(model, CurrentUserId);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("VariantForm", model);
        }

        TempData["Success"] = "Variant added.";
        return RedirectToAction(nameof(Edit), new { id = model.ProductId });
    }

    [HttpGet]
    public async Task<IActionResult> EditVariant(int id)
    {
        var model = await _catalog.GetVariantForEditAsync(id);
        if (model is null) return NotFound();
        return View("VariantForm", model);
    }

    [HttpPost]
    public async Task<IActionResult> EditVariant(VariantFormViewModel model)
    {
        if (!ModelState.IsValid) return View("VariantForm", model);

        var (success, error) = await _catalog.UpdateVariantAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("VariantForm", model);
        }

        TempData["Success"] = "Variant updated.";
        return RedirectToAction(nameof(Edit), new { id = model.ProductId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteVariant(int id, int productId)
    {
        var (success, message) = await _catalog.DeleteVariantAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    private async Task PopulateSelectListsAsync(ProductFormViewModel model)
    {
        model.CategoryOptions = await _catalog.GetCategorySelectListAsync();
        model.BrandOptions = await _catalog.GetBrandSelectListAsync();
    }
}
