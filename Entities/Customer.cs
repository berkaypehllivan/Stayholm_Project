using MYAcademy_StayholmProject.Entities.Common;

namespace MYAcademy_StayholmProject.Entities;

public class Customer : AuditableEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}
