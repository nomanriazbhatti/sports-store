using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Models;
using SportsStore.Web.Services;

namespace SportsStore.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly IStorefrontService _storefront;

    public HomeController(IStorefrontService storefront)
    {
        _storefront = storefront;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _storefront.GetHomeAsync();
        return View(model);
    }

    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        ViewData["StatusCode"] = statusCode ?? 500;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
