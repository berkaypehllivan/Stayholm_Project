namespace MYAcademy_StayholmProject.Dtos.AppUserDtos;

public class UpdateAppUserDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string? Password { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; }
}
