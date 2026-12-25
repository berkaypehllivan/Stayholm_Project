using MYAcademy_StayholmProject.Dtos.CustomerDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface ICustomerService
{
    Task<List<ResultCustomerDto>> GetAllCustomersAsync();
    Task<GetByIdCustomerDto> GetByIdCustomerAsync(string id);
    Task CreateCustomerAsync(CreateCustomerDto createCustomerDto);
    Task<bool> UpdateCustomerAsync(UpdateCustomerDto updateCustomerDto);
    Task<bool> DeleteCustomerAsync(string id);
    Task<bool> IsCustomerInUseAsync(string customerId);
}
