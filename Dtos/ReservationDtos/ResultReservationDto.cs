using MYAcademy_StayholmProject.Entities.Enum;

namespace MYAcademy_StayholmProject.Dtos.ReservationDtos;

public class ResultReservationDto
{
    public string Id { get; set; }
    public string HouseId { get; set; }
    public string HouseTitle { get; set; }
    public string CustomerId { get; set; }
    public string CustomerFullName { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
