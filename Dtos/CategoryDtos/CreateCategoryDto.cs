using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.CategoryDtos;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kategori adı 2-50 karakter arasında olmalıdır.")]
    public string CategoryName { get; set; }

    [Required(ErrorMessage = "Kategori ikonu zorunludur.")]
    public string CategoryIcon { get; set; }

    public bool IsActive { get; set; }
}
