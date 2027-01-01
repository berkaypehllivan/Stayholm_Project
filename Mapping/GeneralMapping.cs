using AutoMapper;
using MYAcademy_StayholmProject.Dtos.AmenityDtos;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Dtos.CancellationDtos;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Dtos.CustomerDtos;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Dtos.WardDtos;
using MYAcademy_StayholmProject.Entities;

namespace MYAcademy_StayholmProject.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<CreateAppUserDto, AppUser>();
        CreateMap<UpdateAppUserDto, AppUser>();
        CreateMap<AppUser, ResultAppUserDto>();
        CreateMap<AppUser, GetByIdAppUserDto>();
        CreateMap<GetByIdAppUserDto, CreateAppUserDto>();
        CreateMap<CreateAppUserDto, UpdateAppUserDto>();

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

        CreateMap<CreateHouseDto, House>();
        CreateMap<UpdateHouseDto, House>();
        CreateMap<House, ResultHouseDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.Ignore())
            .ForMember(dest => dest.AmenityNames, opt => opt.Ignore())
            .ForMember(dest => dest.WardName, opt => opt.Ignore());
        CreateMap<House, GetByIdHouseDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.Ignore())
            .ForMember(dest => dest.AmenityNames, opt => opt.Ignore())
            .ForMember(dest => dest.WardName, opt => opt.Ignore());
        CreateMap<GetByIdHouseDto, CreateHouseDto>();
        CreateMap<CreateHouseDto, UpdateHouseDto>();

        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();
        CreateMap<Customer, ResultCustomerDto>();
        CreateMap<Customer, GetByIdCustomerDto>();
        CreateMap<GetByIdCustomerDto, CreateCustomerDto>();
        CreateMap<CreateCustomerDto, UpdateCustomerDto>();

        CreateMap<CreateReservationDto, Reservation>();
        CreateMap<Reservation, ResultReservationDto>();

        CreateMap<CreateCancellationDto, Cancellation>();
        CreateMap<Cancellation, ResultCancellationDto>();

        CreateMap<CreateWardDto, Ward>();
        CreateMap<UpdateWardDto, Ward>();
        CreateMap<Ward, ResultWardDto>();
        CreateMap<Ward, GetByIdWardDto>();
        CreateMap<GetByIdWardDto, CreateWardDto>();
        CreateMap<CreateWardDto, UpdateWardDto>();
    }
}
