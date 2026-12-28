using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.AuthDtos;

public class LoginDto
{
    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Parola zorunludur."), DataType(DataType.Password)]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
}
