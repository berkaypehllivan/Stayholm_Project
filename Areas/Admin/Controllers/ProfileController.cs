using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Areas.Admin.ViewModels;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Services.Concrete;
using System.Security.Claims;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

[Authorize]
public class ProfileController : AdminBaseController
{
    private readonly IAppUserService _appUserService;

    public ProfileController(IAppUserService appUserService)
    {
        _appUserService = appUserService;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrWhiteSpace(CurrentUserId))
            return await ForceSignOutAsync();

        var vm = await BuildViewModelAsync(CurrentUserId);
        if (vm is null)
            return await ForceSignOutAsync();

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(
        [Bind(Prefix = "Profile")] UpdateProfileDto dto)
    {
        if (string.IsNullOrWhiteSpace(CurrentUserId))
            return await ForceSignOutAsync();

        if (!ModelState.IsValid)
        {
            ViewData["ActiveForm"] = "Profile";
            var invalidVm = await BuildViewModelAsync(CurrentUserId, dto);
            return invalidVm is null ? await ForceSignOutAsync() : View(nameof(Index), invalidVm);
        }

        OperationResult result = await _appUserService.UpdateProfileAsync(CurrentUserId, dto);
        if (!result.Success)
        {
            ViewData["ActiveForm"] = "Profile";
            ModelState.AddModelError(string.Empty, result.Error ?? "Profil güncellenemedi.");
            var errorVm = await BuildViewModelAsync(CurrentUserId, dto);
            return errorVm is null ? await ForceSignOutAsync() : View(nameof(Index), errorVm);
        }

        await RefreshUserClaimsAsync(dto);

        TempData["SuccessMessage"] = "Profil bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        [Bind(Prefix = "ChangePassword")] ChangePasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(CurrentUserId))
            return await ForceSignOutAsync();

        if (!ModelState.IsValid)
        {
            ViewData["ActiveForm"] = "Password";
            var invalidVm = await BuildViewModelAsync(CurrentUserId);
            return invalidVm is null ? await ForceSignOutAsync() : View(nameof(Index), invalidVm);
        }

        OperationResult result = await _appUserService.ChangePasswordAsync(
            CurrentUserId,
            dto.CurrentPassword,
            dto.NewPassword);

        if (!result.Success)
        {
            ViewData["ActiveForm"] = "Password";
            ModelState.AddModelError(string.Empty, result.Error ?? "Şifre güncellenemedi.");
            var errorVm = await BuildViewModelAsync(CurrentUserId);
            return errorVm is null ? await ForceSignOutAsync() : View(nameof(Index), errorVm);
        }

        TempData["SuccessMessage"] = "Şifreniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<ProfileViewModel?> BuildViewModelAsync(
        string userId,
        UpdateProfileDto? postedProfile = null)
    {
        var user = await _appUserService.GetByIdAppUserAsync(userId);
        if (user is null)
            return null;

        return new ProfileViewModel
        {
            Profile = postedProfile ?? new UpdateProfileDto
            {
                Name = user.Name,
                Surname = user.Surname,
                PhoneNumber = user.PhoneNumber,
                Country = user.Country,
                City = user.City,
                Role = user.Role
            },
            ChangePassword = new ChangePasswordDto(),
            Email = user.Email,
            IsEmailConfirmed = user.IsEmailConfirmed,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    private async Task RefreshUserClaimsAsync(UpdateProfileDto dto)
    {
        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var authResult = await HttpContext.AuthenticateAsync(scheme);
        if (!authResult.Succeeded || authResult.Principal is null)
            return;

        var updatedFullName = $"{dto.Name.Trim()} {dto.Surname.Trim()}".Trim();
        var updatedRole = dto.Role?.Trim() ?? string.Empty;

        var claims = authResult.Principal.Claims
            .Where(c => c.Type != ClaimTypes.Name && c.Type != ClaimTypes.Role)
            .ToList();

        claims.Add(new Claim(ClaimTypes.Name, updatedFullName));
        claims.Add(new Claim(ClaimTypes.Role, updatedRole));

        var identity = new ClaimsIdentity(claims, scheme);
        await HttpContext.SignInAsync(scheme, new ClaimsPrincipal(identity), authResult.Properties);
    }

    private async Task<IActionResult> ForceSignOutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }
}
