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
        value.CustomerId = existing.CustomerId;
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
        var reviews = await _reviewCollection.Find(x => true).ToListAsync();
        var dtos = _mapper.Map<List<ResultReviewDto>>(reviews);
        return await FillHouseTitlesAsync(reviews, dtos);
    }

    public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
    {
        var review = await _reviewCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (review is null)
            return null;

        var dto = _mapper.Map<GetByIdReviewDto>(review);
        var filled = await FillHouseTitlesAsync(new List<Review> { review }, new List<GetByIdReviewDto> { dto });
        return filled.First();
    }

    private async Task<List<TDto>> FillHouseTitlesAsync<TDto>(List<Review> reviews, List<TDto> dtos) where TDto : ResultReviewDto
    {
        var houseIds = reviews.Select(x => x.HouseId).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
        var houses = houseIds.Count > 0
            ? await _houseCollection.Find(x => houseIds.Contains(x.Id)).ToListAsync()
            : new List<House>();

        var houseDict = houses.ToDictionary(x => x.Id, x => x.Title);

        foreach (var dto in dtos)
        {
            dto.HouseTitle = houseDict.TryGetValue(dto.HouseId, out var title) ? title : "Kaldırılan İlan";
        }

        return dtos;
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
