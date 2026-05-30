using MiniErp.DTOs;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;
using MiniErp.Services.Interfaces;

namespace MiniErp.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo;

    public InvoiceService(IInvoiceRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<InvoiceResponseDto>> GetAllAsync()
    {
        var invoices = await _repo.GetAllAsync();
        return invoices.Select(MapToDto);
    }

    public async Task<InvoiceResponseDto?> GetByIdAsync(int id)
    {
        var invoice = await _repo.GetByIdAsync(id);
        return invoice is null ? null : MapToDto(invoice);
    }

    public async Task<InvoiceResponseDto?> GetByOrderIdAsync(int orderId)
    {
        var invoice = await _repo.GetByOrderIdAsync(orderId);
        return invoice is null ? null : MapToDto(invoice);
    }

    public static InvoiceResponseDto MapToDto(Invoice i) => new()
    {
        Id = i.Id,
        SalesOrderId = i.SalesOrderId,
        InvoiceNumber = i.InvoiceNumber,
        IssueDate = i.IssueDate,
        DueDate = i.DueDate,
        TotalAmount = i.TotalAmount,
        Status = i.Status.ToString()
    };
}
