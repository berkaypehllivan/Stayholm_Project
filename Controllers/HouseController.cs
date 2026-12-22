using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Controllers;

public class HouseController : Controller
{
    private readonly IHouseService _houseService;
    private readonly ICategoryService _categoryService;

    public HouseController(IHouseService houseService, ICategoryService categoryService)
    {
        _houseService = houseService;
        _categoryService = categoryService;
    }

    private async Task LoadCategoriesAsync(bool onlyActive = true, string? selectedCategoryId = null)
    {
        var allCategories = await _categoryService.GetAllCategoriesAsync();

        var filtered = allCategories
            .Where(x => !onlyActive || x.IsActive || (!string.IsNullOrEmpty(selectedCategoryId) && x.CategoryId == selectedCategoryId))
            .OrderBy(x => x.CategoryName);

        ViewBag.CategoryList = filtered
            .Select(x => new SelectListItem
            {
                Value = x.CategoryId,
                Text = x.CategoryName,
                Selected = !string.IsNullOrEmpty(selectedCategoryId) && x.CategoryId == selectedCategoryId
            })
            .ToList();
    }

    [HttpGet]
    public async Task<IActionResult> CreateHouse()
    {
        await LoadCategoriesAsync(onlyActive: true);
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(onlyActive: true, createHouseDto.CategoryId);
            return View(createHouseDto);
        }

        await _houseService.CreateHouseAsync(createHouseDto);
        return RedirectToAction("HouseList");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteHouse(string id)
    {
        await _houseService.DeleteHouseAsync(id);
        return RedirectToAction("HouseList");
    }
    public async Task<IActionResult> HouseList()
    {
        var values = await _houseService.GetAllHousesAsync();
        var allCategories = await _categoryService.GetAllCategoriesAsync();

        ViewBag.CategoryMap = allCategories
            .Where(x => !string.IsNullOrWhiteSpace(x.CategoryId))
            .ToDictionary(x => x.CategoryId, x => x.CategoryName ?? "Belirtilmemiş");

        return View(values);
    }
}