using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.AmenityDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class AmenityService : IAmenityService
{
    private readonly IMongoCollection<Amenity> _amenityCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public AmenityService(IMapper mapper, MongoDbContext dbContext)
    {
        _amenityCollection = dbContext.Amenities;
        _houseCollection = dbContext.Houses;
        _mapper = mapper;
    }

    public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
    {
        var value = _mapper.Map<Amenity>(createAmenityDto);
        value.SetCreateAudit();
        await _amenityCollection.InsertOneAsync(value);
    }

    public async Task<bool> DeleteAmenityAsync(string id)
    {
        var result = await _amenityCollection.DeleteOneAsync(x => x.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
    {
        var values = await _amenityCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultAmenityDto>>(values);
    }

    public async Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id)
    {
        var value = await _amenityCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdAmenityDto>(value);
    }

    public async Task<bool> IsAmenityInUseAsync(string amenityId) => await _houseCollection.Find(x => x.AmenityIds.Contains(amenityId)).AnyAsync();

    public async Task<bool> UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
    {
        var existing = await _amenityCollection.Find(x => x.Id == updateAmenityDto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var value = _mapper.Map<Amenity>(updateAmenityDto);
        value.Id = existing.Id;
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.SetUpdateAudit();

        var result = await _amenityCollection.FindOneAndReplaceAsync(x => x.Id == updateAmenityDto.Id, value);
        return result is not null;
    }
}
