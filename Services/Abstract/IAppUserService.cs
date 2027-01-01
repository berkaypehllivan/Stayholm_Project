using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Concrete;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IAppUserService
{
    Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
    Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
    Task<OperationResult> CreateAppUserAsync(CreateAppUserDto dto);
    Task<OperationResult> UpdateAppUserAsync(UpdateAppUserDto dto);
    Task<bool> DeleteAppUserAsync(string id);
    Task<AppUser?> ValidateCredentialsAsync(string email, string password);

    Task<OperationResult> UpdateProfileAsync(string id, UpdateProfileDto dto);
    Task<OperationResult> ChangePasswordAsync(string id, string currentPassword, string newPassword);
}
