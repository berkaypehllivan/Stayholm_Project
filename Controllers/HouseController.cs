using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Controllers;

public class HouseController : Controller
{
    private readonly IHouseService _houseService;

    public HouseController(IHouseService houseService)
    {
        _houseService = houseService;
    }

    [HttpGet]
    public IActionResult CreateHouse()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
    {
        await _houseService.CreateHouseAsync(createHouseDto);
        return RedirectToAction("HouseList");
    }

    public async Task<IActionResult> HouseList()
    {
        var values = await _houseService.GetAllHousesAsync();
        return View(values);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteHouse(string id)
    {
        await _houseService.DeleteHouseAsync(id);
        return RedirectToAction("HouseList");
    }

    [HttpGet]
    public async Task<IActionResult> UpdateHouse(string id)
    {
        var value = await _houseService.GetByIdHouseAsync(id);
        return View(value);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
    {
        await _houseService.UpdateHouseAsync(updateHouseDto);
        return RedirectToAction("HouseList");
    }
}