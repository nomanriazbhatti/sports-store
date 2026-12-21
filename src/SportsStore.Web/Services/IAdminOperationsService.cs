using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface IAdminOperationsService
{
    Task<AdminDashboardViewModel> GetDashboardAsync();
    Task<AdminOrderListViewModel> GetAdminOrdersAsync(OrderStatus? status, DateTime? fromDate, DateTime? toDate, string? orderNumber);
    Task<Order?> GetAdminOrderDetailsAsync(int orderId);
    Task<AdminReportsViewModel> GetReportsAsync(DateTime fromDate, DateTime toDate);
    string BuildCsv(string reportType, AdminReportsViewModel reports);
}
