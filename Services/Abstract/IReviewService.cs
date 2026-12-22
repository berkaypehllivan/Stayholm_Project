using MYAcademy_StayholmProject.Dtos.ReviewDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface IReviewService
{
    Task CreateReviewAsync(CreateReviewDto createReviewDto);
    Task<bool> UpdateReviewAsync(UpdateReviewDto updateReviewDto);
    Task<bool> DeleteReviewAsync(string id);
    Task<List<ResultReviewDto>> GetAllReviewsAsync();
    Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
}
