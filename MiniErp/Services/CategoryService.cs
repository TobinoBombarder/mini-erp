using MiniErp.DTOs;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;
using MiniErp.Services.Interfaces;

namespace MiniErp.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repo.GetAllAsync();
        return categories.Select(MapToDto);
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        return category is null ? null : MapToDto(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryRequestDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _repo.AddAsync(category);
        await _repo.SaveChangesAsync();
        return MapToDto(category);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(int id, CategoryRequestDto dto)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null) return null;

        category.Name = dto.Name;
        category.Description = dto.Description;

        await _repo.UpdateAsync(category);
        await _repo.SaveChangesAsync();
        return MapToDto(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null) return false;

        await _repo.DeleteAsync(category);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static CategoryResponseDto MapToDto(Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description
    };
}
