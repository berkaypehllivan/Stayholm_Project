using MYAcademy_StayholmProject.Entities.Common;

namespace MYAcademy_StayholmProject.Entities;

public class Ward : AuditableEntity
{
    public string Name { get; set; }
    public string KanjiName { get; set; }
    public string Description { get; set; }
    public string NearestStation { get; set; }
    public int StationDistanceMinutes { get; set; }
}
