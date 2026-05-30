using MiniErp.Entities.Enums;

namespace MiniErp.Entities;

public class Invoice
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }

    public SalesOrder SalesOrder { get; set; } = null!;
}
