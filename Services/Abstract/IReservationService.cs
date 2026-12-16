using MYAcademy_StayholmProject.Dtos.ReservationDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IReservationService
{
    Task<List<ResultReservationDto>> GetAllReservationsAsync();
    Task CreateReservationAsync(CreateReservationDto createReservationDto);
    Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);
    Task DeleteReservationAsync(string id);
    Task<GetByIdReservationDto> GetByIdReservationAsync(string id);
}
