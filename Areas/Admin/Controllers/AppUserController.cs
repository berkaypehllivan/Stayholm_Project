using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Services.Concrete;
using System.Security.Claims;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class AppUserController : AdminBaseController
{
    private readonly IAppUserService _appUserService;
    private readonly IMapper _mapper;

    public AppUserController(IMapper mapper, IAppUserService appUserService)
    {
        _mapper = mapper;
        _appUserService = appUserService;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> AppUserList() => View(await _appUserService.GetAllAppUsersAsync());

    [HttpGet]
    public async Task<IActionResult> CreateAppUser(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return View(new CreateAppUserDto { IsActive = true });

        var existing = await _appUserService.GetByIdAppUserAsync(id);
        if (existing is null)
            return NotFound();

        ViewData["AppUserId"] = id;
        return View(_mapper.Map<CreateAppUserDto>(existing));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAppUser(string? id, CreateAppUserDto dto)
    {
        var isCreate = string.IsNullOrEmpty(id);

        if (isCreate && string.IsNullOrEmpty(dto.Password))
            ModelState.AddModelError(nameof(dto.Password), "Parola zorunludur.");

        if (!isCreate && id == CurrentUserId && !dto.IsActive)
            ModelState.AddModelError(string.Empty, "Kendi hesabınızı pasifleştiremezsiniz.");

        if (ModelState.IsValid)
        {
            OperationResult result;
            if (isCreate)
                result = await _appUserService.CreateAppUserAsync(dto);
            else
            {
                var updateDto = _mapper.Map<UpdateAppUserDto>(dto);
                updateDto.Id = id!;
                result = await _appUserService.UpdateAppUserAsync(updateDto);
            }

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Kullanıcı kaydedildi.";
                return RedirectToAction("AppUserList");
            }
            ModelState.AddModelError(string.Empty, result.Error!);
        }

        ViewData["AppUserId"] = id;
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAppUser(string id)
    {
        if (id == CurrentUserId)
        {
            TempData["ErrorMessage"] = "Kendi hesabınızı silemezsiniz.";
            return RedirectToAction(nameof(AppUserList));
        }

        if (!await _appUserService.DeleteAppUserAsync(id))
            return NotFound();

        TempData["SuccessMessage"] = "Kullanıcı silindi.";
        return RedirectToAction(nameof(AppUserList));
    }
}
