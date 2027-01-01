using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.CancellationDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class CancellationController : AdminBaseController
{
    private readonly ICancellationService _cancellationService;
    private readonly IReservationService _reservationService;

    public CancellationController(IReservationService reservationService, ICancellationService cancellationService)
    {
        _reservationService = reservationService;
        _cancellationService = cancellationService;
    }

    public async Task<IActionResult> CancellationList() => View(await _cancellationService.GetAllCancellationsAsync());

    [HttpGet]
    public async Task<IActionResult> CreateCancellation(string? reservationId)
    {
        await PopulateReservationsAsync();
        return View(new CreateCancellationDto { ReservationId = reservationId });
    }

    [HttpPost]
    public async Task<IActionResult> CreateCancellation(CreateCancellationDto createCancellationDto)
    {
        if (ModelState.IsValid)
        {
            var result = await _cancellationService.CreateCancellationAsync(createCancellationDto);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Rezervasyon iptal edildi.";
                return RedirectToAction("CancellationList");
            }
            ModelState.AddModelError(string.Empty, result.Error!);
        }

        await PopulateReservationsAsync();
        return View(createCancellationDto);
    }

    [HttpPost]
    public async Task<IActionResult> CompleteRefund(string id)
    {
        var result = await _cancellationService.CompleteRefundAsync(id);
        if (result.Success)
            TempData["SuccessMessage"] = "İade tamamlandı.";
        else
            TempData["ErrorMessage"] = result.Error;


        return RedirectToAction("CancellationList");
    }

    private async Task PopulateReservationsAsync()
    {
        var reservations = await _reservationService.GetAllReservationsAsync();
        ViewData["ReservationOptions"] = reservations.Where(x => ReservationStatuses.Active.Contains(x.Status)).ToList();
    }
}
