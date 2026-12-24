using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class CategoryService : ICategoryService
{
    private readonly IMongoCollection<Category> _categoryCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public CategoryService(IMapper mapper, MongoDbContext dbContext)
    {

        _categoryCollection = dbContext.Categories;
        _houseCollection = dbContext.Houses;
        _mapper = mapper;
    }

    public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        var value = _mapper.Map<Category>(createCategoryDto);
        value.SetCreateAudit();
        await _categoryCollection.InsertOneAsync(value);
    }

    public async Task<bool> DeleteCategoryAsync(string id)
    {
        var result = await _categoryCollection.DeleteOneAsync(x => x.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
    {
        var values = await _categoryCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultCategoryDto>>(values);
    }

    public async Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id)
    {
        var value = await _categoryCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdCategoryDto>(value);
    }

    public async Task<bool> IsCategoryInUseAsync(string categoryId) => await _houseCollection.Find(x => x.CategoryId == categoryId).AnyAsync();

    public async Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
    {
        var existing = await _categoryCollection.Find(x => x.Id == updateCategoryDto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return false;

        var value = _mapper.Map<Category>(updateCategoryDto);
        value.Id = existing.Id;
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.SetUpdateAudit();

        var result = await _categoryCollection.FindOneAndReplaceAsync(x => x.Id == updateCategoryDto.Id, value);
        return result is not null;
    }
}
