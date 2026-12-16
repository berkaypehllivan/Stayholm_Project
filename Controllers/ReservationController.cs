using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Controllers;

public class ReservationController : Controller
{
    private readonly IReservationService _reservationService;

    public ReservationController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }


    public async Task<IActionResult> ReservationList()
    {
        var values = await _reservationService.GetAllReservationsAsync();
        return View(values);
    }

    public IActionResult CreateReservation()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
    {
        await _reservationService.CreateReservationAsync(createReservationDto);
        return RedirectToAction("ReservationList");
    }
}