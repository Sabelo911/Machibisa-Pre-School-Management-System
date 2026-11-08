using Preschool.Application.DTOs.Dashboard;

namespace Preschool.Application.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}