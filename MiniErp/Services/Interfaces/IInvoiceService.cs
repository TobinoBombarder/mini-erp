using MiniErp.DTOs;

namespace MiniErp.Services.Interfaces;

public interface IInvoiceService
{
    Task<IEnumerable<InvoiceResponseDto>> GetAllAsync();
    Task<InvoiceResponseDto?> GetByIdAsync(int id);
    Task<InvoiceResponseDto?> GetByOrderIdAsync(int orderId);
}
