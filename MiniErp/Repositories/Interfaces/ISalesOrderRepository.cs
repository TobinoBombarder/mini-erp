using MiniErp.Entities;
using MiniErp.Entities.Enums;

namespace MiniErp.Repositories.Interfaces;

public interface ISalesOrderRepository : IGenericRepository<SalesOrder>
{
    Task<SalesOrder?> GetWithDetailsAsync(int id);
    Task<IEnumerable<SalesOrder>> GetAllWithDetailsAsync();
    Task<IEnumerable<SalesOrder>> GetRecentOrdersAsync(int count);
}
