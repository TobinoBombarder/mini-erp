using Microsoft.EntityFrameworkCore;
using MiniErp.Data;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;

namespace MiniErp.Repositories;

public class SalesOrderRepository : GenericRepository<SalesOrder>, ISalesOrderRepository
{
    public SalesOrderRepository(AppDbContext context) : base(context) { }

    public async Task<SalesOrder?> GetWithDetailsAsync(int id)
        => await _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Invoice)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IEnumerable<SalesOrder>> GetAllWithDetailsAsync()
        => await _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Invoice)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<IEnumerable<SalesOrder>> GetRecentOrdersAsync(int count)
        => await _context.SalesOrders
            .Include(o => o.Customer)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .Take(count)
            .ToListAsync();
}
