using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class ReviewService : IReviewService
{
    private readonly IMongoCollection<Review> _reviewCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public ReviewService(IMapper mapper, MongoDbContext dbContext)
    {
        _reviewCollection = dbContext.Reviews;
        _houseCollection = dbContext.Houses;
        _mapper = mapper;
    }

    public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
    {
        var value = _mapper.Map<Review>(createReviewDto);
        value.Status = ReviewStatus.Pending;
        value.SetCreateAudit();
        await _reviewCollection.InsertOneAsync(value);

        await RecalculateHouseRatingAsync(value.HouseId);
    }

    public async Task<bool> UpdateReviewAsync(UpdateReviewDto updateReviewDto)
    {
        var existing = await _reviewCollection.Find(x => x.Id == updateReviewDto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var value = _mapper.Map<Review>(updateReviewDto);
        value.Id = existing.Id;
        value.HouseId = existing.HouseId;
        value.AppUserId = existing.AppUserId;
        value.ReservationId = existing.ReservationId;
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.SetUpdateAudit();

        var result = await _reviewCollection.FindOneAndReplaceAsync(x => x.Id == updateReviewDto.Id, value);
        if (result is null)
            return false;

        await RecalculateHouseRatingAsync(existing.HouseId);
        return true;
    }

    public async Task<bool> DeleteReviewAsync(string id)
    {
        var existing = await _reviewCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var result = await _reviewCollection.DeleteOneAsync(x => x.Id == id);
        if (!result.IsAcknowledged || result.DeletedCount == 0)
            return false;

        await RecalculateHouseRatingAsync(existing.HouseId);
        return true;
    }

    public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
    {
        var values = await _reviewCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultReviewDto>>(values);
    }

    public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
    {
        var value = await _reviewCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdReviewDto>(value);
    }

    private async Task RecalculateHouseRatingAsync(string houseId)
    {
        var approvedReviews = await _reviewCollection
            .Find(x => x.HouseId == houseId && x.Status == ReviewStatus.Approved)
            .ToListAsync();

        var reviewCount = approvedReviews.Count;
        var averageRating = reviewCount > 0 ? approvedReviews.Average(x => x.Rating) : 0;

        var update = Builders<House>.Update
            .Set(x => x.Rating, averageRating)
            .Set(x => x.ReviewCount, reviewCount);

        await _houseCollection.UpdateOneAsync(x => x.Id == houseId, update);
    }

}
