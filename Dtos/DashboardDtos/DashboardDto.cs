using MYAcademy_StayholmProject.Dtos.ReservationDtos;

namespace MYAcademy_StayholmProject.Dtos.DashboardDtos;

public class DashboardDto
{
    public int ActiveHouseCount { get; set; }
    public int CustomerCount { get; set; }
    public int PendingReservationCount { get; set; }
    public int PendingReviewCount { get; set; }
    public int PendingRefundCount { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public decimal TotalRefunded { get; set; }
    public double OccupancyRate { get; set; }
    public List<MonthlyRevenueDto> RevenueByMonth { get; set; } = new();
    public List<StatusCountDto> StatusDistribution { get; set; } = new();
    public List<TopHouseDto> TopHouses { get; set; } = new();
    public List<ResultReservationDto> UpcomingCheckIns { get; set; } = new();
    public List<ResultReservationDto> RecentReservations { get; set; } = new();
}
