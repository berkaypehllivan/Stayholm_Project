using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.HouseDtos;

public class CreateHouseDto
{
    [Required(ErrorMessage = "Konaklama adı zorunludur.")]
    [StringLength(120, ErrorMessage = "Konaklama adı en fazla 120 karakter olabilir.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir zorunludur.")]
    public string City { get; set; } = "Tokyo";

    [Required(ErrorMessage = "Semt / ilçe zorunludur.")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    public string CategoryId { get; set; } = string.Empty;

    [Range(1, 10000000, ErrorMessage = "Gecelik ücret 0'dan büyük olmalıdır.")]
    public decimal PricePerNight { get; set; }

    [Range(1, 50, ErrorMessage = "Misafir kapasitesi en az 1 olmalıdır.")]
    public int GuestCapacity { get; set; } = 2;

    [Range(0, 50, ErrorMessage = "Yatak odası sayısı negatif olamaz.")]
    public int BedroomCount { get; set; } = 1;

    [Range(0, 50, ErrorMessage = "Banyo sayısı negatif olamaz.")]
    public int BathroomCount { get; set; } = 1;

    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public List<string> Amenities { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}