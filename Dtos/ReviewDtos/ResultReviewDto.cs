using MYAcademy_StayholmProject.Entities.Enum;

namespace MYAcademy_StayholmProject.Dtos.ReviewDtos;

public class ResultReviewDto
{
    public string Id { get; set; }
    public string HouseId { get; set; }
    public string HouseTitle { get; set; }
    public string CustomerId { get; set; }
    public string ReservationId { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; }
    public ReviewStatus Status { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}