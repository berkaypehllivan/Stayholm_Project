using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class ReservationService : IReservationService
{
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMongoCollection<Customer> _customerCollection;
    private readonly IMapper _mapper;

    public ReservationService(IMapper mapper, MongoDbContext dbContext)
    {
        _reservationCollection = dbContext.Reservations;
        _houseCollection = dbContext.Houses;
        _customerCollection = dbContext.Customers;
        _mapper = mapper;
    }

    public async Task<OperationResult> CreateReservationAsync(CreateReservationDto dto)
    {
        var value = _mapper.Map<Reservation>(dto);
        value.CheckInDate = value.CheckInDate.Date;
        value.CheckOutDate = value.CheckOutDate.Date;

        if (value.CheckOutDate <= value.CheckInDate)
            return new(false, "Çıkış tarihi girişten sonra olmalıdır.");

        var house = await _houseCollection.Find(x => x.Id == value.HouseId).FirstOrDefaultAsync();
        if (house is null || !house.IsActive)
            return new(false, "Seçilen konaklama rezervasyon için uygun değil.");

        if (!await _customerCollection.Find(x => x.Id == value.CustomerId && x.IsActive).AnyAsync())
            return new(false, "Seçilen müşteri kaydı bulunamadı veya pasif durumda.");

        if (value.GuestCount > house.GuestCapacity)
            return new(false, $"Bu konaklama en fazla {house.GuestCapacity} misafir alabilir.");

        var overlaps = await _reservationCollection.Find(x =>
        x.HouseId == value.HouseId &&
        ReservationStatuses.Active.Contains(x.Status) &&
        x.CheckInDate < value.CheckOutDate &&
        x.CheckOutDate > value.CheckInDate).AnyAsync();

        if (overlaps)
            return new(false, "Seçilen tarihlerde konaklama dolu.");

        value.TotalPrice = (value.CheckOutDate - value.CheckInDate).Days * house.PricePerNight;
        value.Status = ReservationStatus.Pending;
        value.IsActive = true;
        value.SetCreateAudit();

        await _reservationCollection.InsertOneAsync(value);
        return new(true);
    }
    public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
    {
        var reservations = await _reservationCollection.Find(x => true)
            .SortByDescending(x => x.CheckInDate).ToListAsync();

        var houseIds = reservations.Select(x => x.HouseId).Distinct().ToList();
        var customerIds = reservations.Select(x => x.CustomerId).Distinct().ToList();

        var houses = (await _houseCollection.Find(x => houseIds.Contains(x.Id)).ToListAsync())
    .ToDictionary(x => x.Id, x => x.Title);
        var customers = (await _customerCollection.Find(x => customerIds.Contains(x.Id)).ToListAsync())
            .ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        var dtos = _mapper.Map<List<ResultReservationDto>>(reservations);
        foreach (var dto in dtos)
        {
            dto.HouseTitle = houses.GetValueOrDefault(dto.HouseId, "Kaldırılan ilan");
            dto.CustomerFullName = customers.GetValueOrDefault(dto.CustomerId, "-");
        }

        return dtos;
    }

    public async Task<OperationResult> UpdateStatusAsync(string id, ReservationStatus status)
    {
        var value = await _reservationCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (value is null)
            return new(false, "Rezervasyon bulunamadı.");

        var current = value.Status;
        var allowed = (current, status) switch
        {
            (ReservationStatus.Pending, ReservationStatus.Confirmed) => true,
            (ReservationStatus.Pending, ReservationStatus.Cancelled) => true,
            (ReservationStatus.Confirmed, ReservationStatus.Completed) => true,
            (ReservationStatus.Confirmed, ReservationStatus.Cancelled) => true,
            _ => false
        };
        if (!allowed)
            return new(false, "Bu durum değişikliği yapılamaz.");

        value.Status = status;
        value.SetUpdateAudit();

        var result = await _reservationCollection.ReplaceOneAsync(x => x.Id == id && x.Status == current, value);

        return result.ModifiedCount > 0
            ? new(true)
            : new(false, "Kayıt bu sırada değişti, lütfen tekrar deneyin.");
    }
}