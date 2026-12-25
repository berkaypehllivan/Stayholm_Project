using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Concrete;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IReservationService
{
    Task<List<ResultReservationDto>> GetAllReservationsAsync();
    Task<OperationResult> CreateReservationAsync(CreateReservationDto dto);
    Task<OperationResult> UpdateStatusAsync(string id, ReservationStatus status);
}
