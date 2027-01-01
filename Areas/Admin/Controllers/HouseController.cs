using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class HouseController : AdminBaseController
{
    private readonly IHouseService _houseService;
    private readonly ICategoryService _categoryService;
    private readonly IAmenityService _amenityService;
    private readonly IMapper _mapper;

    public HouseController(IMapper mapper, IHouseService houseService, ICategoryService categoryService, IAmenityService amenityService)
    {
        _mapper = mapper;
        _houseService = houseService;
        _categoryService = categoryService;
        _amenityService = amenityService;
    }

    private async Task PopulateSelectionListsAsync()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        ViewData["CategoryOptions"] = categories.Where(x => x.IsActive).ToList();

        var amenities = await _amenityService.GetAllAmenitiesAsync();
        ViewData["AmenityOptions"] = amenities.Where(x => x.IsActive).ToList();
    }

    [HttpGet]
    public async Task<IActionResult> CreateHouse(string? id)
    {
        await PopulateSelectionListsAsync();

        if (string.IsNullOrEmpty(id))
            return View(new CreateHouseDto());

        var existing = await _houseService.GetByIdHouseAsync(id);
        if (existing is null)
            return NotFound();

        var model = _mapper.Map<CreateHouseDto>(existing);
        ViewData["HouseId"] = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateHouse(string? id, CreateHouseDto createHouseDto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSelectionListsAsync();
            ViewData["HouseId"] = id;
            return View(createHouseDto);
        }

        if (string.IsNullOrEmpty(id))
        {
            await _houseService.CreateHouseAsync(createHouseDto);
            TempData["SuccessMessage"] = "Ev başarıyla eklendi.";
        }
        else
        {
            var updateDto = _mapper.Map<UpdateHouseDto>(createHouseDto);
            updateDto.Id = id;

            var isUpdated = await _houseService.UpdateHouseAsync(updateDto);
            if (!isUpdated)
                return NotFound();

            TempData["SuccessMessage"] = "Ev başarıyla güncellendi.";
        }

        return RedirectToAction("HouseList");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteHouse(string id)
    {
        if (await _houseService.IsHouseInUseAsync(id))
        {
            TempData["ErrorMessage"] = "Aktif rezervasyonu olan ev silinemez.";
            return RedirectToAction("HouseList");
        }

        var isDeleted = await _houseService.DeleteHouseAsync(id);
        if (!isDeleted)
            return NotFound();

        TempData["SuccessMessage"] = "Ev başarıyla silindi.";
        return RedirectToAction("HouseList");
    }

    public async Task<IActionResult> HouseList()
    {
        var values = await _houseService.GetAllHousesAsync();
        return View(values);
    }
}