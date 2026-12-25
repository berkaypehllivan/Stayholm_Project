using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.ReservationDtos;

public class CreateReservationDto : IValidatableObject
{
    [Required(ErrorMessage = "Konaklama seçiniz.")]
    public string HouseId { get; set; }

    [Required(ErrorMessage = "Müşteri seçiniz.")]
    public string CustomerId { get; set; }

    [Required(ErrorMessage = "Giriş tarihi zorunludur."), DataType(DataType.Date)]
    public DateTime? CheckInDate { get; set; }

    [Required(ErrorMessage = "Çıkış tarihi zorunludur."), DataType(DataType.Date)]
    public DateTime? CheckOutDate { get; set; }

    [Range(1, 50, ErrorMessage = "Misafir sayısı 1-50 arasında olmalıdır.")]
    public int GuestCount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (CheckOutDate <= CheckInDate)
            yield return new ValidationResult("Çıkış tarihi giriş tarihinden önce olamaz.", new[] { nameof(CheckOutDate) });
    }
}
