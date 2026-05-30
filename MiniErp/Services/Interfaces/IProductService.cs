using MiniErp.DTOs;

namespace MiniErp.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductRequestDto dto);
    Task<ProductResponseDto?> UpdateAsync(int id, ProductRequestDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ProductResponseDto>> GetLowStockAsync();
}
