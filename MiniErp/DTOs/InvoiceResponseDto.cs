using MiniErp.Entities.Enums;

namespace MiniErp.DTOs;

public class InvoiceResponseDto
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}
