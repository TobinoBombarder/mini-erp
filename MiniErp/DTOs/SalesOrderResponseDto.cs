using MiniErp.Entities.Enums;

namespace MiniErp.DTOs;

public class SalesOrderResponseDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = [];
    public InvoiceResponseDto? Invoice { get; set; }
}
