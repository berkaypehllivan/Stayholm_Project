using MYAcademy_StayholmProject.Dtos.CategoryDtos;

namespace MYAcademy_StayholmProject.Services.Abstract;

public interface ICategoryService
{
    Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
    Task CreateCategoryAsync(CreateCategoryDto categoryDto);
    Task<bool> UpdateCategoryAsync(UpdateCategoryDto categoryDto);
    Task<bool> DeleteCategoryAsync(string id);
    Task<bool> IsCategoryInUseAsync(string categoryId);
    Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id);
}
