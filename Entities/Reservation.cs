using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Entities.Enum;

namespace MYAcademy_StayholmProject.Entities;

public static class ReservationStatuses
{
    public static readonly List<ReservationStatus> Active = new() { ReservationStatus.Pending, ReservationStatus.Confirmed };
}

public class Reservation : AuditableEntity
{
    public string HouseId { get; set; }
    public string CustomerId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; }
}
