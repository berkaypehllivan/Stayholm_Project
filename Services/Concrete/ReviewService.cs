using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class ReviewService : IReviewService
{
    private readonly IMongoCollection<Review> _reviewCollection;
    private readonly IMapper _mapper;

    public ReviewService(IMapper mapper, IOptions<DatabaseSettings> databaseSettings)
    {
        var mongoClient = new MongoClient(databaseSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(databaseSettings.Value.DatabaseName);
        _reviewCollection = mongoDatabase.GetCollection<Review>(databaseSettings.Value.ReviewCollectionName);

        _mapper = mapper;
    }

    public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
    {
        var value = _mapper.Map<Review>(createReviewDto);
        await _reviewCollection.InsertOneAsync(value);
    }

    public async Task DeleteReviewAsync(string id)
    {
        await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
    }

    public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
    {
        var values = await _reviewCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultReviewDto>>(values);
    }

    public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
    {
        var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdReviewDto>(value);
    }

    public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
    {
        var value = _mapper.Map<Review>(updateReviewDto);
        await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
    }
}
