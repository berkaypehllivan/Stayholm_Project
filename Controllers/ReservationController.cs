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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
    {
        if (createReservationDto.CheckOutDate.Date <= createReservationDto.CheckInDate.Date)
        {
            ModelState.AddModelError(nameof(createReservationDto.CheckOutDate), "Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }

        if (createReservationDto.GuestCount < 1)
        {
            ModelState.AddModelError(nameof(createReservationDto.GuestCount), "Misafir sayısı en az 1 olmalıdır.");
        }

        if (createReservationDto.TotalPrice < 0)
        {
            ModelState.AddModelError(nameof(createReservationDto.TotalPrice), "Toplam tutar negatif olamaz.");
        }

        if (!ModelState.IsValid)
        {
            return View(createReservationDto);
        }

        await _reservationService.CreateReservationAsync(createReservationDto);
        return RedirectToAction(nameof(ReservationList));
    }
}