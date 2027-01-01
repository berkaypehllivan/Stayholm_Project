using MYAcademy_StayholmProject.Dtos.AppUserDtos;

namespace MYAcademy_StayholmProject.Areas.Admin.ViewModels;

public class ProfileViewModel
{
    public UpdateProfileDto Profile { get; set; } = new();
    public ChangePasswordDto ChangePassword { get; set; } = new();

    public string Email { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
