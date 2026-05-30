using Microsoft.EntityFrameworkCore;
using MiniErp.Data;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;

namespace MiniErp.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetAllWithCategoryAsync()
        => await _context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Product?> GetWithCategoryAsync(int id)
        => await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        => await _context.Products
            .Include(p => p.Category)
            .Where(p => p.StockQuantity <= p.LowStockThreshold)
            .AsNoTracking()
            .ToListAsync();
}
