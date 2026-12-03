using AutoMapper;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Entities;

namespace MYAcademy_StayholmProject.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<Category, CreateCategoryDto>().ReverseMap();
        CreateMap<Category, UpdateCategoryDto>().ReverseMap();
        CreateMap<Category, ResultCategoryDto>().ReverseMap();
        CreateMap<Category, GetByIdCategoryDto>().ReverseMap();
    }
}
