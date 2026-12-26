using AutoMapper;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.CancellationDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class CancellationService : ICancellationService
{
    private readonly IMongoCollection<Cancellation> _cancellationCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly IReservationService _reservationService;
    private readonly IMapper _mapper;

    public CancellationService(IMapper mapper, MongoDbContext dbContext, IReservationService reservationService)
    {

        _mapper = mapper;
        _reservationService = reservationService;
        _cancellationCollection = dbContext.Cancellations;
        _reservationCollection = dbContext.Reservations;
    }

    public async Task<OperationResult> CompleteRefundAsync(string id)
    {
        var value = await _cancellationCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (value is null || value.RefundStatus != RefundStatus.Pending)
            return new(false, "Beklenen bir iade bulunamadı.");

        value.RefundStatus = RefundStatus.Completed;
        value.SetUpdateAudit();
        await _cancellationCollection.ReplaceOneAsync(x => x.Id == id, value);
        return new(true);
    }

    public async Task<OperationResult> CreateCancellationAsync(CreateCancellationDto dto)
    {
        var reservation = await _reservationCollection
            .Find(x => x.Id == dto.ReservationId).FirstOrDefaultAsync();

        if (reservation is null || !ReservationStatuses.Active.Contains(reservation.Status))
            return new(false, "Bu rezervasyon iptal edilemez.");

        if (dto.RefundAmount > reservation.TotalPrice)
            return new(false, "İade tutarı rezervasyon tutarını aşamaz.");

        var previous = reservation.Status;
        reservation.Status = ReservationStatus.Cancelled;
        reservation.SetUpdateAudit();

        var updated = await _reservationCollection.ReplaceOneAsync(
            x => x.Id == reservation.Id && x.Status == previous, reservation);

        if (updated.ModifiedCount == 0)
            return new(false, "Kayıt bu sırada değişti, tekrar deneyin.");

        var value = _mapper.Map<Cancellation>(dto);
        value.RefundStatus = value.RefundAmount > 0 ? RefundStatus.Pending : RefundStatus.NotRequired;
        value.IsActive = true;
        value.SetCreateAudit();

        try
        {
            await _cancellationCollection.InsertOneAsync(value);
        }
        catch (MongoException)
        {
            reservation.Status = previous;
            await _reservationCollection.ReplaceOneAsync(x => x.Id == reservation.Id, reservation);
            throw;
        }

        return new(true);
    }

    public async Task<List<ResultCancellationDto>> GetAllCancellationsAsync()
    {
        var values = await _cancellationCollection.Find(x => true)
            .SortByDescending(x => x.CreatedAt).ToListAsync();
        var reservations = (await _reservationService.GetAllReservationsAsync())
            .ToDictionary(x => x.Id);

        var dtos = _mapper.Map<List<ResultCancellationDto>>(values);
        foreach (var dto in dtos)
        {
            if (!reservations.TryGetValue(dto.ReservationId, out var reservation))
                continue;

            dto.HouseTitle = reservation.HouseTitle;
            dto.CustomerFullName = reservation.CustomerFullName;
            dto.TotalPrice = reservation.TotalPrice;
        }

        return dtos;
    }
}
