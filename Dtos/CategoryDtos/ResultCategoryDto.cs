namespace MYAcademy_StayholmProject.Dtos.CategoryDtos;

public class ResultCategoryDto
{
    public string Id { get; set; }
    public string CategoryName { get; set; }
    public string CategoryIcon { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
