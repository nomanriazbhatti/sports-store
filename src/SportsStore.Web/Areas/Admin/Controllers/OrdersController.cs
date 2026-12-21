using Microsoft.AspNetCore.Mvc;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.Services;

namespace SportsStore.Web.Areas.Admin.Controllers;

public class OrdersController : AdminBaseController
{
    private readonly IAdminOperationsService _ops;
    private readonly IOrderService _orderService;

    public OrdersController(IAdminOperationsService ops, IOrderService orderService)
    {
        _ops = ops;
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(OrderStatus? status, DateTime? fromDate, DateTime? toDate, string? orderNumber)
    {
        var model = await _ops.GetAdminOrdersAsync(status, fromDate, toDate, orderNumber);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _ops.GetAdminOrderDetailsAsync(id);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus, string? note)
    {
        var (success, message) = await _orderService.UpdateOrderStatusAsync(id, newStatus, CurrentUserId ?? "admin", note);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
