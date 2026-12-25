using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.AmenityDtos;

public class UpdateAmenityDto
{
    [Required(ErrorMessage = "Olanak Id zorunludur.")]
    public string Id { get; set; }

    [Required(ErrorMessage = "Olanak adı zorunludur.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Olanak adı 2-50 karakter arasında olmalıdır.")]
    public string Name { get; set; }

    public bool IsActive { get; set; }
}
