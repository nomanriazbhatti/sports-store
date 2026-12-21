using System.ComponentModel.DataAnnotations;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalCustomers { get; set; }
    public int TotalProducts { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalSales { get; set; }
    public int PendingOrders { get; set; }
    public List<ProductVariant> LowStockVariants { get; set; } = new();
    public List<Order> RecentOrders { get; set; } = new();
    public List<string> ChartLabels { get; set; } = new();
    public List<int> ChartOrderCounts { get; set; } = new();
}

public class AdminOrderListViewModel
{
    public OrderStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? OrderNumber { get; set; }
    public List<Order> Orders { get; set; } = new();
}

public class CreateReviewViewModel
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;
}

public class DailySalesRow
{
    public DateTime Date { get; set; }
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}

public class ProductSalesRow
{
    public string ProductName { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class OrderStatusReportRow
{
    public OrderStatus Status { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalValue { get; set; }
}

public class CustomerOrderHistoryRow
{
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
}

public class AdminReportsViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<DailySalesRow> DailySales { get; set; } = new();
    public List<ProductSalesRow> ProductSales { get; set; } = new();
    public List<OrderStatusReportRow> StatusSummary { get; set; } = new();
    public List<CustomerOrderHistoryRow> CustomerHistory { get; set; } = new();
}
