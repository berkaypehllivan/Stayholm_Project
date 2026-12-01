using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class HouseService : IHouseService
{
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public HouseService(IMapper mapper, IOptions<DatabaseSettings> databaseSettings)
    {
        var mongoClient = new MongoClient(databaseSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(databaseSettings.Value.DatabaseName);
        _houseCollection = mongoDatabase.GetCollection<House>(databaseSettings.Value.HouseCollectionName);

        _mapper = mapper;
    }

    public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
    {
        var value = _mapper.Map<House>(createHouseDto);
        await _houseCollection.InsertOneAsync(value);
    }

    public async Task DeleteHouseAsync(string id)
    {
        await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
    }

    public async Task<List<ResultHouseDto>> GetAllHousesAsync()
    {
        var values = await _houseCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultHouseDto>>(values);
    }

    public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
    {
        var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdHouseDto>(value);
    }

    public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
    {
        var value = _mapper.Map<House>(updateHouseDto);
        await _houseCollection.FindOneAndReplaceAsync(x => x.HouseId == updateHouseDto.HouseId, value);
    }
}
