using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class AdminOperationsService : IAdminOperationsService
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminOperationsService(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<AdminDashboardViewModel> GetDashboardAsync()
    {
        var customers = await _userManager.GetUsersInRoleAsync("Customer");
        var totalProducts = await _db.Products.CountAsync(p => p.IsActive);
        var totalOrders = await _db.Orders.CountAsync();
        var pendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        var totalSales = await _db.Orders
            .Where(o => o.Status == OrderStatus.Delivered)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var lowStockVariants = await _db.ProductVariants
            .Include(v => v.Product)
            .Where(v => v.IsActive && v.Product.IsActive && v.StockQuantity <= 5)
            .OrderBy(v => v.StockQuantity)
            .Take(10)
            .ToListAsync();

        var recentOrders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Payment)
            .OrderByDescending(o => o.PlacedAtUtc)
            .Take(8)
            .ToListAsync();

        var startDay = DateTime.UtcNow.Date.AddDays(-6);
        var recentOrderDates = await _db.Orders
            .Where(o => o.PlacedAtUtc >= startDay)
            .Select(o => o.PlacedAtUtc.Date)
            .ToListAsync();

        var chartLabels = new List<string>();
        var chartCounts = new List<int>();
        for (int i = 0; i < 7; i++)
        {
            var day = startDay.AddDays(i);
            chartLabels.Add(day.ToString("dd MMM"));
            chartCounts.Add(recentOrderDates.Count(d => d == day));
        }

        return new AdminDashboardViewModel
        {
            TotalCustomers = customers.Count,
            TotalProducts = totalProducts,
            TotalOrders = totalOrders,
            TotalSales = totalSales,
            PendingOrders = pendingOrders,
            LowStockVariants = lowStockVariants,
            RecentOrders = recentOrders,
            ChartLabels = chartLabels,
            ChartOrderCounts = chartCounts
        };
    }

    public async Task<AdminOrderListViewModel> GetAdminOrdersAsync(
        OrderStatus? status,
        DateTime? fromDate,
        DateTime? toDate,
        string? orderNumber)
    {
        var query = _db.Orders
            .Include(o => o.User)
            .Include(o => o.Payment)
            .Include(o => o.Items)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(o => o.PlacedAtUtc >= fromDate.Value.Date);

        if (toDate.HasValue)
        {
            var end = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.PlacedAtUtc < end);
        }

        if (!string.IsNullOrWhiteSpace(orderNumber))
        {
            var term = orderNumber.Trim();
            query = query.Where(o => o.OrderNumber.Contains(term));
        }

        return new AdminOrderListViewModel
        {
            Status = status,
            FromDate = fromDate,
            ToDate = toDate,
            OrderNumber = orderNumber,
            Orders = await query.OrderByDescending(o => o.PlacedAtUtc).ToListAsync()
        };
    }

    public async Task<Order?> GetAdminOrderDetailsAsync(int orderId)
    {
        return await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .Include(o => o.StatusHistory.OrderBy(h => h.ChangedAtUtc))
            .ThenInclude(h => h.ChangedByUser)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<AdminReportsViewModel> GetReportsAsync(DateTime fromDate, DateTime toDate)
    {
        var start = fromDate.Date;
        var endExclusive = toDate.Date.AddDays(1);

        var orders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(oi => oi.ProductVariant)
            .Where(o => o.PlacedAtUtc >= start && o.PlacedAtUtc < endExclusive)
            .ToListAsync();

        var dailySales = orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .GroupBy(o => o.PlacedAtUtc.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailySalesRow
            {
                Date = g.Key,
                OrderCount = g.Count(),
                Revenue = g.Sum(o => o.TotalAmount)
            })
            .ToList();

        var productSales = orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SelectMany(o => o.Items)
            .GroupBy(oi => new { oi.ProductNameSnapshot, oi.VariantLabelSnapshot, Sku = oi.ProductVariant?.Sku ?? "" })
            .Select(g => new ProductSalesRow
            {
                ProductName = g.Key.ProductNameSnapshot,
                VariantLabel = g.Key.VariantLabelSnapshot,
                Sku = g.Key.Sku,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(r => r.Revenue)
            .ToList();

        var statusSummary = orders
            .GroupBy(o => o.Status)
            .OrderBy(g => g.Key)
            .Select(g => new OrderStatusReportRow
            {
                Status = g.Key,
                OrderCount = g.Count(),
                TotalValue = g.Sum(o => o.TotalAmount)
            })
            .ToList();

        var customerHistory = orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .GroupBy(o => new { o.UserId, Name = o.User.FullName, Email = o.User.Email ?? "" })
            .Select(g => new CustomerOrderHistoryRow
            {
                CustomerName = g.Key.Name,
                Email = g.Key.Email,
                OrderCount = g.Count(),
                TotalSpent = g.Sum(o => o.TotalAmount)
            })
            .OrderByDescending(c => c.TotalSpent)
            .ToList();

        return new AdminReportsViewModel
        {
            FromDate = start,
            ToDate = toDate.Date,
            DailySales = dailySales,
            ProductSales = productSales,
            StatusSummary = statusSummary,
            CustomerHistory = customerHistory
        };
    }

    public string BuildCsv(string reportType, AdminReportsViewModel reports)
    {
        var sb = new StringBuilder();
        switch (reportType.ToLowerInvariant())
        {
            case "daily":
                sb.AppendLine("Date,Orders,RevenuePKR");
                foreach (var r in reports.DailySales)
                    sb.AppendLine($"{r.Date:yyyy-MM-dd},{r.OrderCount},{r.Revenue.ToString("0.00", CultureInfo.InvariantCulture)}");
                break;

            case "products":
                sb.AppendLine("Product,Variant,SKU,QuantitySold,RevenuePKR");
                foreach (var r in reports.ProductSales)
                    sb.AppendLine($"{EscapeCsv(r.ProductName)},{EscapeCsv(r.VariantLabel)},{EscapeCsv(r.Sku)},{r.QuantitySold},{r.Revenue.ToString("0.00", CultureInfo.InvariantCulture)}");
                break;

            case "status":
                sb.AppendLine("Status,Orders,TotalValuePKR");
                foreach (var r in reports.StatusSummary)
                    sb.AppendLine($"{r.Status},{r.OrderCount},{r.TotalValue.ToString("0.00", CultureInfo.InvariantCulture)}");
                break;

            case "customers":
                sb.AppendLine("CustomerName,Email,Orders,TotalSpentPKR");
                foreach (var r in reports.CustomerHistory)
                    sb.AppendLine($"{EscapeCsv(r.CustomerName)},{EscapeCsv(r.Email)},{r.OrderCount},{r.TotalSpent.ToString("0.00", CultureInfo.InvariantCulture)}");
                break;
        }
        return sb.ToString();
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        // Neutralize spreadsheet formula injection
        if (value.StartsWith('=') || value.StartsWith('+') || value.StartsWith('-') || value.StartsWith('@'))
            value = "'" + value;

        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return $"\"{value.Replace("\"", "\"\"")}\"";

        return value;
    }
}
