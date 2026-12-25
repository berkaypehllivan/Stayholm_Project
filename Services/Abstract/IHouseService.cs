using MYAcademy_StayholmProject.Dtos.HouseDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IHouseService
{
    Task CreateHouseAsync(CreateHouseDto createHouseDto);
    Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto);
    Task<bool> DeleteHouseAsync(string id);
    Task<List<ResultHouseDto>> GetAllHousesAsync();
    Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
    Task<bool> IsHouseInUseAsync(string houseId);
}
