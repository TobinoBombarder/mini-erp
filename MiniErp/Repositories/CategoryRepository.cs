using MiniErp.Data;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;

namespace MiniErp.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }
}
