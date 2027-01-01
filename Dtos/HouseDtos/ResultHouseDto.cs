namespace MYAcademy_StayholmProject.Dtos.HouseDtos;

public class ResultHouseDto
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string WardId { get; set; }
    public string CategoryId { get; set; }
    public string CategoryName { get; set; }
    public decimal PricePerNight { get; set; }
    public int GuestCapacity { get; set; }
    public int BedroomCount { get; set; }
    public int BathroomCount { get; set; }
    public double Rating { get; set; }
    public string WardName { get; set; }
    public int ReviewCount { get; set; }
    public List<string> AmenityIds { get; set; }
    public List<string> AmenityNames { get; set; }
    public List<string> ImageUrls { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}