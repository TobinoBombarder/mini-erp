using Microsoft.EntityFrameworkCore;
using MiniErp.Data;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;

namespace MiniErp.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context) { }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        => await _context.Customers
            .AnyAsync(c => c.Email == email && (excludeId == null || c.Id != excludeId));
}
