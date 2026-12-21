using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly IAdminOperationsService _ops;

    public DashboardController(IAdminOperationsService ops)
    {
        _ops = ops;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _ops.GetDashboardAsync();
        return View(model);
    }
}
