using MYAcademy_StayholmProject.Entities.Common;

namespace MYAcademy_StayholmProject.Entities;

public class AppUser : AuditableEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? Role { get; set; }
    public bool IsEmailConfirmed { get; set; }
}
