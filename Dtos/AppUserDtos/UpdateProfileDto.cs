using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.AppUserDtos;

public class UpdateProfileDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [MaxLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [MaxLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string Surname { get; set; } = string.Empty;

    [MaxLength(25, ErrorMessage = "Telefon numarası en fazla 25 karakter olabilir.")]
    [RegularExpression(@"^\+?[0-9()\s]+$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    public string? PhoneNumber { get; set; }

    [MaxLength(60, ErrorMessage = "Ülke en fazla 60 karakter olabilir.")]
    public string? Country { get; set; }

    [MaxLength(60, ErrorMessage = "Şehir en fazla 60 karakter olabilir.")]
    public string? City { get; set; }

    [MaxLength(60, ErrorMessage = "Ünvan en fazla 60 karakter olabilir.")]
    public string? Role { get; set; }
}
