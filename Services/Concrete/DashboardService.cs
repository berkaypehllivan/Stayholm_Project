using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.DashboardDtos;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;
using System.Globalization;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class DashboardService : IDashboardService
{
    private readonly MongoDbContext _dbContext;
    private readonly IReservationService _reservationService;

    public DashboardService(IReservationService reservationService, MongoDbContext dbContext)
    {
        _reservationService = reservationService;
        _dbContext = dbContext;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var today = DateTime.Today;
        var thisMonth = new DateTime(today.Year, today.Month, 1);
        var culture = CultureInfo.GetCultureInfo("tr-TR");

        var reservations = await _reservationService.GetAllReservationsAsync();
        var houses = await _dbContext.Houses.Find(x => x.IsActive).ToListAsync();
        var refunds = await _dbContext.Cancellations.Find(x => x.RefundStatus == RefundStatus.Completed).ToListAsync();

        var revenueByMonth = Enumerable.Range(0, 6)
            .Select(i => thisMonth.AddMonths(i - 5))
            .Select(month => new MonthlyRevenueDto
            {
                Month = month.ToString("MMM yyyy", culture),
                Revenue = reservations
                    .Where(x => (x.Status == ReservationStatus.Confirmed ||
                        x.Status == ReservationStatus.Completed) &&
                        x.CheckInDate.Year == month.Year &&
                        x.CheckInDate.Month == month.Month)
                    .Sum(x => x.TotalPrice)
            })
            .ToList();

        var houseIds = houses.Select(x => x.Id).ToHashSet();
        var occupiedCount = reservations
            .Where(x => (x.Status == ReservationStatus.Confirmed ||
                 x.Status == ReservationStatus.Completed) &&
                x.CheckInDate.Date <= today && x.CheckOutDate.Date > today &&
                houseIds.Contains(x.HouseId))
            .Select(x => x.HouseId)
            .Distinct()
            .Count();

        return new DashboardDto
        {
            ActiveHouseCount = houses.Count,
            CustomerCount = (int)await _dbContext.Customers.CountDocumentsAsync(x => true),
            PendingReservationCount = reservations.Count(x => x.Status == ReservationStatus.Pending),
            PendingReviewCount = (int)await _dbContext.Reviews
                .CountDocumentsAsync(x => x.Status == ReviewStatus.Pending),
            PendingRefundCount = (int)await _dbContext.Cancellations
                .CountDocumentsAsync(x => x.RefundStatus == RefundStatus.Pending),
            MonthlyRevenue = revenueByMonth[^1].Revenue,
            TotalRefunded = refunds.Sum(x => x.RefundAmount),
            OccupancyRate = houses.Count == 0
                ? 0
                : Math.Round(occupiedCount * 100d / houses.Count, 1),
            RevenueByMonth = revenueByMonth,
            StatusDistribution = Enum.GetValues<ReservationStatus>()
                .Select(status => new StatusCountDto
                {
                    Status = status.ToString(),
                    Count = reservations.Count(x => x.Status == status)
                })
                .ToList(),
            TopHouses = reservations
                .Where(x => x.Status != ReservationStatus.Cancelled)
                .GroupBy(x => x.HouseId)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => new TopHouseDto
                {
                    Title = g.First().HouseTitle,
                    ReservationCount = g.Count()
                })
                .ToList(),
            UpcomingCheckIns = reservations
                .Where(x => x.Status == ReservationStatus.Confirmed &&
                            x.CheckInDate.Date >= today &&
                            x.CheckInDate.Date < today.AddDays(7))
                .OrderBy(x => x.CheckInDate)
                .ToList(),
            RecentReservations = reservations
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToList()
        };
    }
}
