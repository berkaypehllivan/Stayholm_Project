using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.HouseDtos;

public class CreateHouseDto
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Başlık 5-150 karakter arasında olmalıdır.")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(2000, MinimumLength = 20, ErrorMessage = "Açıklama 20-2000 karakter arasında olmalıdır.")]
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
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public decimal PricePerNight { get; set; }

    [Required(ErrorMessage = "Misafir kapasitesi zorunludur.")]
    [Range(1, 50, ErrorMessage = "Misafir kapasitesi 1-50 arasında olmalıdır.")]
    public int GuestCapacity { get; set; }

    [Required(ErrorMessage = "Yatak odası sayısı zorunludur.")]
    [Range(1, 20, ErrorMessage = "Yatak odası sayısı 1-20 arasında olmalıdır.")]
    public int BedroomCount { get; set; }

    [Required(ErrorMessage = "Banyo sayısı zorunludur.")]
    [Range(1, 20, ErrorMessage = "Banyo sayısı 1-20 arasında olmalıdır.")]
    public int BathroomCount { get; set; }

    public List<string> AmenityIds { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
}
