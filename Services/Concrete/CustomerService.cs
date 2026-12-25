using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.CustomerDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class CustomerService : ICustomerService
{
    private readonly IMongoCollection<Customer> _customerCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMapper _mapper;

    public CustomerService(IMapper mapper, MongoDbContext dbContext)
    {
        _customerCollection = dbContext.Customers;
        _reservationCollection = dbContext.Reservations;
        _mapper = mapper;
    }

    public async Task CreateCustomerAsync(CreateCustomerDto createCustomerDto)
    {
        var value = _mapper.Map<Customer>(createCustomerDto);
        value.SetCreateAudit();
        await _customerCollection.InsertOneAsync(value);
    }

    public async Task<bool> UpdateCustomerAsync(UpdateCustomerDto updateCustomerDto)
    {
        var existing = await _customerCollection.Find(x => x.Id == updateCustomerDto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var value = _mapper.Map<Customer>(updateCustomerDto);
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.SetUpdateAudit();

        var result = await _customerCollection.FindOneAndReplaceAsync(x => x.Id == updateCustomerDto.Id, value);
        return result is not null;
    }

    public async Task<bool> DeleteCustomerAsync(string id)
    {
        var result = await _customerCollection.DeleteOneAsync(x => x.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<List<ResultCustomerDto>> GetAllCustomersAsync()
    {
        var values = await _customerCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultCustomerDto>>(values);
    }

    public async Task<GetByIdCustomerDto> GetByIdCustomerAsync(string id)
    {
        var value = await _customerCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdCustomerDto>(value);
    }

    public async Task<bool> IsCustomerInUseAsync(string customerId) => await _reservationCollection.Find(x => x.CustomerId == customerId).AnyAsync();
}
