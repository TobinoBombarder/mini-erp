using MiniErp.Data;
using MiniErp.DTOs;
using MiniErp.Entities;
using MiniErp.Entities.Enums;
using MiniErp.Repositories.Interfaces;
using MiniErp.Services;
using MiniErp.Services.Interfaces;

namespace MiniErp.Services;

public class SalesOrderService : ISalesOrderService
{
    private readonly ISalesOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly IInvoiceRepository _invoiceRepo;
    private readonly AppDbContext _context;

    public SalesOrderService(
        ISalesOrderRepository orderRepo,
        IProductRepository productRepo,
        ICustomerRepository customerRepo,
        IInvoiceRepository invoiceRepo,
        AppDbContext context)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
        _customerRepo = customerRepo;
        _invoiceRepo = invoiceRepo;
        _context = context;
    }

    public async Task<IEnumerable<SalesOrderResponseDto>> GetAllAsync()
    {
        var orders = await _orderRepo.GetAllWithDetailsAsync();
        return orders.Select(MapToDto);
    }

    public async Task<SalesOrderResponseDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepo.GetWithDetailsAsync(id);
        return order is null ? null : MapToDto(order);
    }

    public async Task<SalesOrderResponseDto> CreateOrderAsync(CreateOrderDto dto)
    {
        if (!await _customerRepo.ExistsAsync(dto.CustomerId))
            throw new KeyNotFoundException($"Customer with id {dto.CustomerId} not found.");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new SalesOrder
            {
                CustomerId = dto.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                Notes = dto.Notes
            };

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();

            decimal total = 0;
            foreach (var itemDto in dto.Items)
            {
                var product = await _productRepo.GetByIdAsync(itemDto.ProductId)
                    ?? throw new KeyNotFoundException($"Product with id {itemDto.ProductId} not found.");

                if (product.StockQuantity < itemDto.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}.");

                var lineTotal = product.Price * itemDto.Quantity;
                var item = new OrderItem
                {
                    SalesOrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price,
                    TotalPrice = lineTotal
                };

                product.StockQuantity -= itemDto.Quantity;
                await _productRepo.UpdateAsync(product);

                await _context.OrderItems.AddAsync(item);
                total += lineTotal;
            }

            order.TotalAmount = total;
            await _orderRepo.UpdateAsync(order);

            var invoiceNumber = await _invoiceRepo.GenerateNextInvoiceNumberAsync();
            var invoice = new Invoice
            {
                SalesOrderId = order.Id,
                InvoiceNumber = invoiceNumber,
                IssueDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30),
                TotalAmount = total,
                Status = InvoiceStatus.Issued
            };

            await _invoiceRepo.AddAsync(invoice);
            await _invoiceRepo.SaveChangesAsync();

            await transaction.CommitAsync();

            var created = await _orderRepo.GetWithDetailsAsync(order.Id);
            return MapToDto(created!);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<SalesOrderResponseDto?> UpdateStatusAsync(int id, OrderStatus status)
    {
        var order = await _orderRepo.GetWithDetailsAsync(id);
        if (order is null) return null;

        if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
            await RestoreStockAsync(order);

        order.Status = status;

        if (order.Invoice is not null)
        {
            order.Invoice.Status = status switch
            {
                OrderStatus.Delivered => InvoiceStatus.Paid,
                OrderStatus.Cancelled => InvoiceStatus.Cancelled,
                _ => order.Invoice.Status
            };
        }

        await _orderRepo.UpdateAsync(order);
        await _orderRepo.SaveChangesAsync();

        return MapToDto(order);
    }

    private async Task RestoreStockAsync(SalesOrder order)
    {
        foreach (var item in order.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId);
            if (product is null) continue;
            product.StockQuantity += item.Quantity;
            await _productRepo.UpdateAsync(product);
        }
    }

    private static SalesOrderResponseDto MapToDto(SalesOrder o) => new()
    {
        Id = o.Id,
        CustomerId = o.CustomerId,
        CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}",
        OrderDate = o.OrderDate,
        Status = o.Status.ToString(),
        TotalAmount = o.TotalAmount,
        Notes = o.Notes,
        Items = o.Items.Select(i => new OrderItemResponseDto
        {
            Id = i.Id,
            SalesOrderId = i.SalesOrderId,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            TotalPrice = i.TotalPrice
        }).ToList(),
        Invoice = o.Invoice is null ? null : InvoiceService.MapToDto(o.Invoice)
    };
}
