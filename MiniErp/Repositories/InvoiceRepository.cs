using Microsoft.EntityFrameworkCore;
using MiniErp.Data;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;

namespace MiniErp.Repositories;

public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(AppDbContext context) : base(context) { }

    public async Task<Invoice?> GetByOrderIdAsync(int orderId)
        => await _context.Invoices
            .FirstOrDefaultAsync(i => i.SalesOrderId == orderId);

    public async Task<string> GenerateNextInvoiceNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.Invoices
            .CountAsync(i => i.IssueDate.Year == year);
        return $"INV-{year}-{count + 1:D5}";
    }
}
