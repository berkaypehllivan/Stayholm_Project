using MYAcademy_StayholmProject.Dtos.DashboardDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}
