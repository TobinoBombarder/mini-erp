using MiniErp.Entities;

namespace MiniErp.Repositories.Interfaces;

public interface IInvoiceRepository : IGenericRepository<Invoice>
{
    Task<Invoice?> GetByOrderIdAsync(int orderId);
    Task<string> GenerateNextInvoiceNumberAsync();
}
