using System.ComponentModel.DataAnnotations;

namespace MYAcademy_StayholmProject.Dtos.WardDtos;

public class UpdateWardDto
{
    public string Id { get; set; }

    [Required(ErrorMessage = "Semt adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Semt adı 2-100 karakter arasında olmalıdır.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Kanji adı zorunludur.")]
    [StringLength(20, MinimumLength = 1, ErrorMessage = "Kanji adı 1-20 karakter arasında olmalıdır.")]
    public string KanjiName { get; set; }

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Açıklama 10-500 karakter arasında olmalıdır.")]
    public string Description { get; set; }

    [Required(ErrorMessage = "En yakın istasyon bilgisi zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "İstasyon adı 2-100 karakter arasında olmalıdır.")]
    public string NearestStation { get; set; }

    [Required(ErrorMessage = "İstasyona uzaklık (dakika) zorunludur.")]
    [Range(0, 180, ErrorMessage = "İstasyona uzaklık 0-180 dakika arasında olmalıdır.")]
    public int StationDistanceMinutes { get; set; }
}