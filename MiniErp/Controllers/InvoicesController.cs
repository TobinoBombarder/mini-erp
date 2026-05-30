using Microsoft.AspNetCore.Mvc;
using MiniErp.DTOs;
using MiniErp.Services.Interfaces;

namespace MiniErp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _service;

    public InvoicesController(IInvoiceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvoiceResponseDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvoiceResponseDto>> GetById(int id)
    {
        var invoice = await _service.GetByIdAsync(id);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<InvoiceResponseDto>> GetByOrderId(int orderId)
    {
        var invoice = await _service.GetByOrderIdAsync(orderId);
        return invoice is null ? NotFound() : Ok(invoice);
    }
}
