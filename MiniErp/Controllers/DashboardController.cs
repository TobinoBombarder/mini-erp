using Microsoft.AspNetCore.Mvc;
using MiniErp.DTOs;
using MiniErp.Services.Interfaces;

namespace MiniErp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardResponseDto>> GetDashboard()
        => Ok(await _service.GetDashboardDataAsync());
}
