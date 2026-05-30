using MiniErp.DTOs;
using MiniErp.Entities.Enums;

namespace MiniErp.Services.Interfaces;

public interface ISalesOrderService
{
    Task<IEnumerable<SalesOrderResponseDto>> GetAllAsync();
    Task<SalesOrderResponseDto?> GetByIdAsync(int id);
    Task<SalesOrderResponseDto> CreateOrderAsync(CreateOrderDto dto);
    Task<SalesOrderResponseDto?> UpdateStatusAsync(int id, OrderStatus status);
}
