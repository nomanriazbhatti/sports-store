using System.Text;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Services;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class ReportsController : AdminBaseController
{
    private readonly IAdminOperationsService _ops;

    public ReportsController(IAdminOperationsService ops)
    {
        _ops = ops;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.UtcNow.Date.AddDays(-30);
        var to = toDate ?? DateTime.UtcNow.Date;
        var model = await _ops.GetReportsAsync(from, to);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv(string type, DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.UtcNow.Date.AddDays(-30);
        var to = toDate ?? DateTime.UtcNow.Date;
        var model = await _ops.GetReportsAsync(from, to);
        var csv = _ops.BuildCsv(type, model);
        var fileName = $"arenafit-{type}-report-{from:yyyyMMdd}-{to:yyyyMMdd}.csv";
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
    }
}
