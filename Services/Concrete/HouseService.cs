using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class HouseService : IHouseService
{
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMongoCollection<Category> _categoryCollection;
    private readonly IMongoCollection<Amenity> _amenityCollection;
    private readonly IMongoCollection<Ward> _wardCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMapper _mapper;

    public HouseService(IMapper mapper, MongoDbContext dbContext)
    {
        _houseCollection = dbContext.Houses;
        _categoryCollection = dbContext.Categories;
        _amenityCollection = dbContext.Amenities;
        _wardCollection = dbContext.Wards;
        _reservationCollection = dbContext.Reservations;
        _mapper = mapper;
    }

    public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
    {
        var value = _mapper.Map<House>(createHouseDto);
        value.AmenityIds ??= new List<string>();
        value.ImageUrls ??= new List<string>();
        value.Rating = 0;
        value.ReviewCount = 0;
        value.SetCreateAudit();
        await _houseCollection.InsertOneAsync(value);
    }

    public async Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto)
    {
        var existing = await _houseCollection.Find(x => x.Id == updateHouseDto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var value = _mapper.Map<House>(updateHouseDto);
        value.Id = existing.Id;
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.Rating = existing.Rating;
        value.ReviewCount = existing.ReviewCount;
        value.AmenityIds ??= new List<string>();
        value.ImageUrls ??= new List<string>();
        value.SetUpdateAudit();

        var result = await _houseCollection.FindOneAndReplaceAsync(x => x.Id == updateHouseDto.Id, value);
        return result is not null;
    }

    public async Task<bool> DeleteHouseAsync(string id)
    {
        var result = await _houseCollection.DeleteOneAsync(x => x.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<List<ResultHouseDto>> GetAllHousesAsync()
    {
        var houses = await _houseCollection.Find(x => true).ToListAsync();
        var dtos = _mapper.Map<List<ResultHouseDto>>(houses);
        return await FillRelatedNamesAsync(houses, dtos);
    }

    public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
    {
        var house = await _houseCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (house is null)
            return null;

        var dto = _mapper.Map<GetByIdHouseDto>(house);
        var filled = await FillRelatedNamesAsync(new List<House> { house }, new List<GetByIdHouseDto> { dto });
        return filled.First();
    }

    private async Task<List<TDto>> FillRelatedNamesAsync<TDto>(List<House> houses, List<TDto> dtos) where TDto : ResultHouseDto
    {
        var categoryIds = houses.Select(x => x.CategoryId).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
        var amenityIds = houses.SelectMany(x => x.AmenityIds ?? new List<string>()).Distinct().ToList();
        var wardIds = houses.Select(x => x.WardId).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();

        var categories = categoryIds.Count > 0
            ? await _categoryCollection.Find(x => categoryIds.Contains(x.Id)).ToListAsync()
            : new List<Category>();
        var amenities = amenityIds.Count > 0
            ? await _amenityCollection.Find(x => amenityIds.Contains(x.Id)).ToListAsync()
            : new List<Amenity>();
        var wards = wardIds.Count > 0
            ? await _wardCollection.Find(x => wardIds.Contains(x.Id)).ToListAsync()
            : new List<Ward>();

        var categoryDict = categories.ToDictionary(x => x.Id, x => x.CategoryName);
        var amenityDict = amenities.ToDictionary(x => x.Id, x => x.Name);
        var wardDict = wards.ToDictionary(x => x.Id, x => x.Name);

        foreach (var dto in dtos)
        {
            dto.CategoryName = categoryDict.TryGetValue(dto.CategoryId, out var catName) ? catName : "—";
            dto.AmenityNames = (dto.AmenityIds ?? new List<string>())
                .Select(aid => amenityDict.TryGetValue(aid, out var aName) ? aName : "-")
                .ToList();
            dto.WardName = wardDict.TryGetValue(dto.WardId, out var wardName) ? wardName : "—";
        }

        return dtos;
    }

    public async Task<bool> IsHouseInUseAsync(string houseId)
    {
        var today = DateTime.Now.AddHours(9).Date;
        return await _reservationCollection.Find(x =>
        x.HouseId == houseId &&
        ReservationStatuses.Active.Contains(x.Status) &&
        x.CheckOutDate >= today).AnyAsync();
    }
}
