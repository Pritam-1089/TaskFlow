namespace TaskFlow.Application.Interfaces;

using TaskFlow.Application.DTOs;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync(int userId);
}
