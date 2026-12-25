using MYAcademy_StayholmProject.Entities.Common;

namespace MYAcademy_StayholmProject.Entities;

public class Category : AuditableEntity
{
    public string CategoryName { get; set; }
    public string CategoryIcon { get; set; }
}
