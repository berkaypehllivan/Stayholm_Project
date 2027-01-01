using MYAcademy_StayholmProject.Dtos.WardDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IWardService
{
    Task CreateWardAsync(CreateWardDto dto);
    Task<bool> UpdateWardAsync(UpdateWardDto dto);
    Task<bool> DeleteWardAsync(string id);
    Task<List<ResultWardDto>> GetAllWardsAsync();
    Task<GetByIdWardDto> GetByIdWardAsync(string id);
    Task<bool> IsWardInUseAsync(string id);
}
