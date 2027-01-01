using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.AmenityDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class AmenityController : AdminBaseController
{
    private readonly IAmenityService _amenityService;
    private readonly IMapper _mapper;

    public AmenityController(IAmenityService amenityService, IMapper mapper)
    {
        _amenityService = amenityService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> CreateAmenity(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return View(new CreateAmenityDto());

        var existing = await _amenityService.GetByIdAmenityAsync(id);
        if (existing is null)
            return NotFound();

        var model = _mapper.Map<CreateAmenityDto>(existing);
        ViewData["AmenityId"] = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAmenity(string? id, CreateAmenityDto createAmenityDto)
    {
        if (!ModelState.IsValid)
        {
            ViewData["AmenityId"] = id;
            return View(createAmenityDto);
        }
        if (string.IsNullOrEmpty(id))
        {
            await _amenityService.CreateAmenityAsync(createAmenityDto);
            TempData["SuccessMessage"] = "Olanak başarıyla eklendi.";
        }
        else
        {
            var updateDto = _mapper.Map<UpdateAmenityDto>(createAmenityDto);
            updateDto.Id = id;

            var isUpdated = await _amenityService.UpdateAmenityAsync(updateDto);
            if (!isUpdated)
                return NotFound();

            TempData["SuccessMessage"] = "Olanak başarıyla güncellendi.";
        }

        return RedirectToAction("AmenityList");
    }


    [HttpPost]
    public async Task<IActionResult> DeleteAmenity(string id)
    {
        if (await _amenityService.IsAmenityInUseAsync(id))
        {
            TempData["ErrorMessage"] = "Bu olanak bir veya daha fazla ev tarafından kullanıldığı için silinemez.";
            return RedirectToAction("CategoryList");
        }
        var isDeleted = await _amenityService.DeleteAmenityAsync(id);
        if (!isDeleted)
            return NotFound();

        TempData["SuccessMessage"] = "Olanak başarıyla silindi.";
        return RedirectToAction("AmenityList");
    }

    public async Task<IActionResult> AmenityList()
    {
        var values = await _amenityService.GetAllAmenitiesAsync();
        return View(values);
    }
}
