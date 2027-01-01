namespace MYAcademy_StayholmProject.Dtos.WardDtos;

public class ResultWardDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string KanjiName { get; set; }
    public string Description { get; set; }
    public string NearestStation { get; set; }
    public int StationDistanceMinutes { get; set; }
    public string ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
