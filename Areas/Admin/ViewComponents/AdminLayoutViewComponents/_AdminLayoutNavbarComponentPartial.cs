using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Areas.Admin.ViewModels;
using System.Security.Claims;

namespace MYAcademy_StayholmProject.Areas.Admin.ViewComponents.AdminLayoutViewComponents;

public class _AdminLayoutNavbarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var fullName = HttpContext.User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        var role = HttpContext.User.FindFirstValue(ClaimTypes.Role);

        var model = new NavbarViewModel
        {
            FullName = fullName,
            Title = string.IsNullOrWhiteSpace(role) ? "Panel Yöneticisi" : role,
            Initials = BuildInitials(fullName)
        };

        return View(model);
    }

    private static string BuildInitials(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "?",
            1 => parts[0][..1].ToUpperInvariant(),
            _ => $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant()
        };
    }
}
