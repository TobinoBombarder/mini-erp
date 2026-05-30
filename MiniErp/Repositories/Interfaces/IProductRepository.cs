using MiniErp.Entities;

namespace MiniErp.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetWithCategoryAsync(int id);
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
}
