namespace MiniErp.DTOs;

public class DashboardResponseDto
{
    public decimal TotalSalesAmount { get; set; }
    public int TotalOrdersCount { get; set; }
    public int TotalCustomersCount { get; set; }
    public int TotalProductsCount { get; set; }
    public List<LowStockAlertDto> LowStockAlerts { get; set; } = [];
    public List<RecentOrderDto> RecentOrders { get; set; } = [];
}

public class LowStockAlertDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
}

public class RecentOrderDto
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}
