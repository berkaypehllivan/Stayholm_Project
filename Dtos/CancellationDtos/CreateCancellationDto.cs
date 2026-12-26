using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.CancellationDtos;

public class CreateCancellationDto
{
    [Required(ErrorMessage = "Rezervasyon seçiniz.")]
    public string ReservationId { get; set; }

    [Required(ErrorMessage = "İptal nedeni zorunludur.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "İptal nedeni 5-500 karakter arasında olmalıdır.")]
    public string Reason { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "İade tutarı negatif olamaz.")]
    public decimal RefundAmount { get; set; }

}
