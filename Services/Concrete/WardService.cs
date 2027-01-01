using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.WardDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class WardService : IWardService
{
    private readonly IMongoCollection<Ward> _wardCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public WardService(IMapper mapper, MongoDbContext dbContext)
    {
        _wardCollection = dbContext.Wards;
        _houseCollection = dbContext.Houses;
        _mapper = mapper;
    }

    public async Task CreateWardAsync(CreateWardDto dto)
    {
        var value = _mapper.Map<Ward>(dto);
        value.SetCreateAudit();
        await _wardCollection.InsertOneAsync(value);
    }

    public async Task<bool> DeleteWardAsync(string id)
    {
        var result = await _wardCollection.DeleteOneAsync(x => x.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<List<ResultWardDto>> GetAllWardsAsync()
    {
        var values = await _wardCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultWardDto>>(values);
    }

    public async Task<GetByIdWardDto> GetByIdWardAsync(string id)
    {
        var value = await _wardCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdWardDto>(value);
    }

    public async Task<bool> IsWardInUseAsync(string id) => await _houseCollection.Find(x => x.WardId == id).AnyAsync();

    public async Task<bool> UpdateWardAsync(UpdateWardDto dto)
    {
        var existing = await _wardCollection.Find(x => x.Id == dto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var value = _mapper.Map<Ward>(dto);
        value.Id = dto.Id;
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.SetUpdateAudit();

        var result = await _wardCollection.FindOneAndReplaceAsync(x => x.Id == dto.Id, value);
        return result is not null;
    }
}
