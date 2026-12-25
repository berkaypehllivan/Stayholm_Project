using MYAcademy_StayholmProject.Dtos.AmenityDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IAmenityService
{
    Task CreateAmenityAsync(CreateAmenityDto createAmenityDto);
    Task<bool> UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto);
    Task<bool> DeleteAmenityAsync(string id);
    Task<bool> IsAmenityInUseAsync(string amenityId);
    Task<List<ResultAmenityDto>> GetAllAmenitiesAsync();
    Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id);
}
