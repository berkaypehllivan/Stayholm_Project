using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class ReservationController : AdminBaseController
{
    private readonly IReservationService _reservationService;
    private readonly IHouseService _houseService;
    private readonly ICustomerService _customerService;

    public ReservationController(IReservationService reservationService, IHouseService houseService, ICustomerService customerService)
    {
        _reservationService = reservationService;
        _houseService = houseService;
        _customerService = customerService;
    }

    public async Task<IActionResult> ReservationList() => View(await _reservationService.GetAllReservationsAsync());

    [HttpGet]
    public async Task<IActionResult> CreateReservation()
    {
        await PopulateSelectionListsAsync();
        return View(new CreateReservationDto());
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
    {
        if (ModelState.IsValid)
        {
            var result = await _reservationService.CreateReservationAsync(createReservationDto);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Rezervasyon başarıyla kaydedildi.";
                return RedirectToAction("ReservationList");
            }
            ModelState.AddModelError(string.Empty, result.Error!);
        }

        await PopulateSelectionListsAsync();
        return View(createReservationDto);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(string id, ReservationStatus status)
    {
        var result = await _reservationService.UpdateStatusAsync(id, status);
        if (result.Success)
            TempData["SuccessMessage"] = "Rezervasyon durumu güncellendi.";
        else
            TempData["ErrorMessage"] = result.Error;

        return RedirectToAction(nameof(ReservationList));
    }

    private async Task PopulateSelectionListsAsync()
    {
        var houses = await _houseService.GetAllHousesAsync();
        ViewData["HouseOptions"] = houses.Where(x => x.IsActive).ToList();

        var customers = await _customerService.GetAllCustomersAsync();
        ViewData["CustomerOptions"] = customers.Where(x => x.IsActive).ToList();
    }
}