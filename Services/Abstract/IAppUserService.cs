using MYAcademy_StayholmProject.Dtos.AppUserDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IAppUserService
{
    Task<List<ResultAppUserDto>> GetAllAppUsers();
    Task CreateAppUserAsync(CreateAppUserDto appUserDto);
    Task UpdateAppUserAsync(UpdateAppUserDto appUserDto);
    Task DeleteAppUserAsync(string id);
    Task GetByIdAppUserAsync(string id);
}
