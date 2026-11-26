using MYAcademy_StayholmProject.Dtos.HouseDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IHouseService
{
    Task<List<ResultHouseDto>> GetAllHousesAsync();
    Task CreateHouseAsync(CreateHouseDto createHouseDto);
    Task UpdateHouseAsync(UpdateHouseDto createHouseDto);
    Task DeleteHouseAsync(string id);
    Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
}
