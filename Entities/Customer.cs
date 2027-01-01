using MYAcademy_StayholmProject.Entities.Common;

namespace MYAcademy_StayholmProject.Entities;

public class Customer : AuditableEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string PasswordHash { get; set; }
    public bool IsEmailConfirmed { get; set; }
    public string EmailConfirmationCode { get; set; }
    public DateTime? EmailConfirmationCodeExpiresAt { get; set; }
    public string PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiresAt { get; set; }
}
