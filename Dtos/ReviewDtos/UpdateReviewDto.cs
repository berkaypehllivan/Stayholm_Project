using MYAcademy_StayholmProject.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.ReviewDtos;

public class UpdateReviewDto
{

    [Required(ErrorMessage = "Review Id zorunludur.")]
    public string Id { get; set; }
    public string HouseId { get; set; }

    public string CustomerId { get; set; }

    public string ReservationId { get; set; }

    [Required(ErrorMessage = "Yorum metni zorunludur.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Yorum 10-1000 karakter arasında olmalıdır.")]
    public string Comment { get; set; }

    [Required(ErrorMessage = "Puan zorunludur.")]
    [Range(1, 5, ErrorMessage = "Puan 1-5 arasında olmalıdır.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Durum zorunludur.")]
    public ReviewStatus Status { get; set; }
    public bool IsActive { get; set; }
}