namespace MYAcademy_StayholmProject.Dtos.HouseDtos;

public class ResultHouseDto
{
    public string HouseId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Desription { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int GuestCapacity { get; set; }
    public int BedroomCount { get; set; }
    public int BathroomCount { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public List<string> Amenities { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}