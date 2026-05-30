using MiniErp.DTOs;

namespace MiniErp.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardDataAsync();
}
