using MiniErp.DTOs;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;
using MiniErp.Services.Interfaces;

namespace MiniErp.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductService(IProductRepository repo, ICategoryRepository categoryRepo)
    {
        _repo = repo;
        _categoryRepo = categoryRepo;
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repo.GetAllWithCategoryAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repo.GetWithCategoryAsync(id);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductRequestDto dto)
    {
        if (!await _categoryRepo.ExistsAsync(dto.CategoryId))
            throw new KeyNotFoundException($"Category with id {dto.CategoryId} not found.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            LowStockThreshold = dto.LowStockThreshold,
            CategoryId = dto.CategoryId
        };

        await _repo.AddAsync(product);
        await _repo.SaveChangesAsync();

        var created = await _repo.GetWithCategoryAsync(product.Id);
        return MapToDto(created!);
    }

    public async Task<ProductResponseDto?> UpdateAsync(int id, ProductRequestDto dto)
    {
        var product = await _repo.GetWithCategoryAsync(id);
        if (product is null) return null;

        if (!await _categoryRepo.ExistsAsync(dto.CategoryId))
            throw new KeyNotFoundException($"Category with id {dto.CategoryId} not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.LowStockThreshold = dto.LowStockThreshold;
        product.CategoryId = dto.CategoryId;

        await _repo.UpdateAsync(product);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetWithCategoryAsync(id);
        return MapToDto(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product is null) return false;

        await _repo.DeleteAsync(product);
        await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ProductResponseDto>> GetLowStockAsync()
    {
        var products = await _repo.GetLowStockProductsAsync();
        return products.Select(MapToDto);
    }

    private static ProductResponseDto MapToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        LowStockThreshold = p.LowStockThreshold,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? string.Empty
    };
}
