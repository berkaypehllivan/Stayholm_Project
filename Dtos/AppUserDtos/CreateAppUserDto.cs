using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.AppUserDtos;

public class CreateAppUserDto
{
    [Required(ErrorMessage = "Ad zorunludur."), StringLength(50, MinimumLength = 2)]
    public string Name { get; set; }

    [Required(ErrorMessage = "Soyad zorunludur."), StringLength(50, MinimumLength = 2)]
    public string Surname { get; set; }

    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress]
    public string Email { get; set; }

    [StringLength(100, MinimumLength = 8, ErrorMessage = "Parola en az 8 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor.")]
    [DataType(DataType.Password)]
    public string? ConfirmPassword { get; set; }

    [Phone] public string? PhoneNumber { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; }
}
