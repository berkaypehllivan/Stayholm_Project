using MYAcademy_StayholmProject.Entities.Enum;

namespace MYAcademy_StayholmProject.Dtos.CancellationDtos;

public class ResultCancellationDto
{
    public string Id { get; set; }
    public string ReservationId { get; set; }
    public string HouseTitle { get; set; }
    public string CustomerFullName { get; set; }
    public decimal TotalPrice { get; set; }
    public string Reason { get; set; }
    public decimal RefundAmount { get; set; }
    public RefundStatus RefundStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}
