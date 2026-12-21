using Microsoft.AspNetCore.Mvc;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Products", new { area = "Admin" });
    }
}
