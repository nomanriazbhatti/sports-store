using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Services;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;
    private readonly ICartService _cart;
    private readonly IProfileService _profile;

    public OrdersController(IOrderService orders, ICartService cart, IProfileService profile)
    {
        _orders = orders;
        _cart = cart;
        _profile = profile;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var list = await _orders.GetCustomerOrdersAsync(CurrentUserId);
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orders.GetCustomerOrderDetailsAsync(CurrentUserId, id);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = await _cart.GetCartAsync(CurrentUserId);
        if (!cart.Items.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (cart.HasStockIssues)
        {
            TempData["Error"] = "Please resolve stock warnings in your cart before checking out.";
            return RedirectToAction("Index", "Cart");
        }

        var addresses = await _profile.GetAddressesAsync(CurrentUserId);
        var defaultAddr = addresses.FirstOrDefault(a => a.IsDefault) ?? addresses.FirstOrDefault();

        var vm = new CheckoutViewModel
        {
            Cart = cart,
            SavedAddresses = addresses,
            SelectedAddressId = defaultAddr?.Id,
            UseNewAddress = !addresses.Any()
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = await _cart.GetCartAsync(CurrentUserId);
        if (!cart.Items.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var addresses = await _profile.GetAddressesAsync(CurrentUserId);
        model.Cart = cart;
        model.SavedAddresses = addresses;

        Address? deliveryAddress = null;

        if (model.UseNewAddress || !addresses.Any())
        {
            if (string.IsNullOrWhiteSpace(model.NewRecipientName))
                ModelState.AddModelError(nameof(model.NewRecipientName), "Recipient name is required.");
            if (string.IsNullOrWhiteSpace(model.NewPhoneNumber))
                ModelState.AddModelError(nameof(model.NewPhoneNumber), "Phone number is required.");
            if (string.IsNullOrWhiteSpace(model.NewAddressLine1))
                ModelState.AddModelError(nameof(model.NewAddressLine1), "Address Line 1 is required.");
            if (string.IsNullOrWhiteSpace(model.NewCity))
                ModelState.AddModelError(nameof(model.NewCity), "City is required.");

            if (!ModelState.IsValid)
            {
                model.UseNewAddress = true;
                return View(model);
            }

            deliveryAddress = await _profile.AddAddressAsync(CurrentUserId, new AddressFormViewModel
            {
                Label = string.IsNullOrWhiteSpace(model.NewLabel) ? "Home" : model.NewLabel,
                RecipientName = model.NewRecipientName!,
                PhoneNumber = model.NewPhoneNumber!,
                AddressLine1 = model.NewAddressLine1!,
                AddressLine2 = model.NewAddressLine2,
                City = model.NewCity!,
                Province = model.NewProvince,
                PostalCode = model.NewPostalCode,
                IsDefault = !addresses.Any()
            });
        }
        else
        {
            if (!model.SelectedAddressId.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Please select a delivery address.");
                return View(model);
            }

            deliveryAddress = await _profile.GetAddressAsync(CurrentUserId, model.SelectedAddressId.Value);
            if (deliveryAddress is null)
            {
                ModelState.AddModelError(string.Empty, "Selected delivery address was not found.");
                return View(model);
            }
        }

        var (success, order, error) = await _orders.PlaceOrderAsync(CurrentUserId, deliveryAddress, model.CustomerNote);
        if (!success || order is null)
        {
            TempData["Error"] = error ?? "Unable to place order.";
            return RedirectToAction("Index", "Cart");
        }

        TempData["Success"] = $"Order {order.OrderNumber} placed successfully!";
        return RedirectToAction(nameof(Confirmation), new { id = order.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await _orders.GetCustomerOrderDetailsAsync(CurrentUserId, id);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id, string? reason)
    {
        var (success, message) = await _orders.CancelCustomerOrderAsync(CurrentUserId, id, reason);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
