using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profileService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ProfileController(
        IProfileService profileService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _profileService = profileService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _profileService.GetProfileAsync(CurrentUserId);
        if (model is null)
        {
            return NotFound();
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Addresses = await _profileService.GetAddressesAsync(CurrentUserId);
            return View(model);
        }

        var updated = await _profileService.UpdateProfileAsync(CurrentUserId, model);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound();
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Password changed successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AddAddress()
    {
        return View("AddressForm", new AddressFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> AddAddress(AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("AddressForm", model);
        }

        await _profileService.AddAddressAsync(CurrentUserId, model);
        TempData["Success"] = "Delivery address added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditAddress(int id)
    {
        var address = await _profileService.GetAddressAsync(CurrentUserId, id);
        if (address is null)
        {
            return NotFound();
        }

        var model = new AddressFormViewModel
        {
            Id = address.Id,
            Label = address.Label,
            RecipientName = address.RecipientName,
            PhoneNumber = address.PhoneNumber,
            AddressLine1 = address.AddressLine1,
            AddressLine2 = address.AddressLine2,
            City = address.City,
            Province = address.Province,
            PostalCode = address.PostalCode,
            IsDefault = address.IsDefault
        };

        return View("AddressForm", model);
    }

    [HttpPost]
    public async Task<IActionResult> EditAddress(AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("AddressForm", model);
        }

        var ok = await _profileService.UpdateAddressAsync(CurrentUserId, model);
        if (!ok)
        {
            return NotFound();
        }

        TempData["Success"] = "Delivery address updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var ok = await _profileService.DeleteAddressAsync(CurrentUserId, id);
        if (!ok)
        {
            TempData["Error"] = "Address not found.";
        }
        else
        {
            TempData["Success"] = "Address deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> SetDefaultAddress(int id)
    {
        var ok = await _profileService.SetDefaultAddressAsync(CurrentUserId, id);
        if (!ok)
        {
            TempData["Error"] = "Address not found.";
        }
        else
        {
            TempData["Success"] = "Default delivery address updated.";
        }
        return RedirectToAction(nameof(Index));
    }
}
