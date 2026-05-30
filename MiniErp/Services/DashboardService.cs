using Microsoft.EntityFrameworkCore;
using MiniErp.Data;
using MiniErp.DTOs;
using MiniErp.Entities.Enums;
using MiniErp.Repositories.Interfaces;
using MiniErp.Services.Interfaces;

namespace MiniErp.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;
    private readonly IProductRepository _productRepo;
    private readonly ISalesOrderRepository _orderRepo;

    public DashboardService(
        AppDbContext context,
        IProductRepository productRepo,
        ISalesOrderRepository orderRepo)
    {
        _context = context;
        _productRepo = productRepo;
        _orderRepo = orderRepo;
    }

    public async Task<DashboardResponseDto> GetDashboardDataAsync()
    {
        var totalSales = await _context.Invoices
            .Where(i => i.Status == InvoiceStatus.Paid)
            .SumAsync(i => (decimal?)i.TotalAmount) ?? 0m;

        var totalOrders = await _context.SalesOrders.CountAsync();
        var totalCustomers = await _context.Customers.CountAsync();
        var totalProducts = await _context.Products.CountAsync();

        var lowStockProducts = await _productRepo.GetLowStockProductsAsync();
        var recentOrders = await _orderRepo.GetRecentOrdersAsync(10);

        return new DashboardResponseDto
        {
            TotalSalesAmount = totalSales,
            TotalOrdersCount = totalOrders,
            TotalCustomersCount = totalCustomers,
            TotalProductsCount = totalProducts,
            LowStockAlerts = lowStockProducts.Select(p => new LowStockAlertDto
            {
                ProductId = p.Id,
                ProductName = p.Name,
                StockQuantity = p.StockQuantity,
                LowStockThreshold = p.LowStockThreshold
            }).ToList(),
            RecentOrders = recentOrders.Select(o => new RecentOrderDto
            {
                OrderId = o.Id,
                CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}",
                OrderDate = o.OrderDate,
                Status = o.Status.ToString(),
                TotalAmount = o.TotalAmount
            }).ToList()
        };
    }
}
