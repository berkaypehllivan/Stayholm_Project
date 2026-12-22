using AutoMapper;
using MYAcademy_StayholmProject.Dtos.AmenityDtos;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities;

namespace MYAcademy_StayholmProject.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<CreateAmenityDto, Amenity>();
        CreateMap<UpdateAmenityDto, Amenity>();
        CreateMap<Amenity, ResultAmenityDto>();
        CreateMap<Amenity, GetByIdAmenityDto>();
        CreateMap<GetByIdAmenityDto, CreateAmenityDto>();
        CreateMap<CreateAmenityDto, UpdateAmenityDto>();


        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        CreateMap<Category, ResultCategoryDto>();
        CreateMap<Category, GetByIdCategoryDto>();
        CreateMap<GetByIdCategoryDto, CreateCategoryDto>();
        CreateMap<CreateCategoryDto, UpdateCategoryDto>();

        CreateMap<CreateReviewDto, Review>();
        CreateMap<UpdateReviewDto, Review>();
        CreateMap<Review, ResultReviewDto>();
        CreateMap<Review, GetByIdReviewDto>();
        CreateMap<GetByIdReviewDto, CreateReviewDto>();
        CreateMap<CreateReviewDto, UpdateReviewDto>();

        CreateMap<Reservation, CreateReservationDto>().ReverseMap();
        CreateMap<Reservation, UpdateReservationDto>().ReverseMap();
        CreateMap<Reservation, ResultReservationDto>().ReverseMap();
        CreateMap<Reservation, GetByIdReservationDto>().ReverseMap();

        CreateMap<House, CreateHouseDto>().ReverseMap();
        CreateMap<House, UpdateHouseDto>().ReverseMap();
        CreateMap<House, ResultHouseDto>().ReverseMap();
        CreateMap<House, GetByIdHouseDto>().ReverseMap();
    }
}
