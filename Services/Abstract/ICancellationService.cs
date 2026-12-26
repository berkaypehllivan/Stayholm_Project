using MYAcademy_StayholmProject.Dtos.CancellationDtos;
using MYAcademy_StayholmProject.Services.Concrete;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface ICancellationService
{
    Task<List<ResultCancellationDto>> GetAllCancellationsAsync();
    Task<OperationResult> CreateCancellationAsync(CreateCancellationDto dto);
    Task<OperationResult> CompleteRefundAsync(string id);
}
