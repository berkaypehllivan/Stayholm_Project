using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.HouseDtos;

public class UpdateHouseDto
{
    [Required(ErrorMessage = "Ev Id zorunludur.")]
    public string Id { get; set; }

    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(150, MinimumLength = 5)]
    public string Title { get; set; }

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(2000, MinimumLength = 20)]
    public string Description { get; set; }

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(100)]
    public string City { get; set; }

    [Required(ErrorMessage = "İlçe zorunludur.")]
    [StringLength(100)]
    public string District { get; set; }

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    public string CategoryId { get; set; }

    [Required(ErrorMessage = "Gecelik fiyat zorunludur.")]
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal PricePerNight { get; set; }

    [Required][Range(1, 50)] public int GuestCapacity { get; set; }
    [Required][Range(1, 20)] public int BedroomCount { get; set; }
    [Required][Range(1, 20)] public int BathroomCount { get; set; }

    public List<string> AmenityIds { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
}

