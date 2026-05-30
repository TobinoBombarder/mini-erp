using MiniErp.Entities;

namespace MiniErp.Repositories.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}
