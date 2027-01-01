using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Dtos.ReservationDtos;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class ReviewController : AdminBaseController
{
    private readonly IReviewService _reviewService;
    private readonly ICustomerService _customerService;
    private readonly IHouseService _houseService;
    private readonly IReservationService _reservationService;
    private readonly IMapper _mapper;

    public ReviewController(IMapper mapper, IReviewService reviewService, ICustomerService customerService, IHouseService houseService, IReservationService reservationService)
    {
        _mapper = mapper;
        _reviewService = reviewService;
        _customerService = customerService;
        _houseService = houseService;
        _reservationService = reservationService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateReview(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            await PopulateSelectionListsAsync(isEdit: false);
            return View(new CreateReviewDto { Status = ReviewStatus.Pending, IsActive = true });
        }

        var existing = await _reviewService.GetByIdReviewAsync(id);
        if (existing is null)
            return NotFound();

        var model = _mapper.Map<CreateReviewDto>(existing);
        await PopulateSelectionListsAsync(
            isEdit: true,
            selectedHouseId: model.HouseId,
            selectedCustomerId: model.CustomerId,
            selectedReservationId: model.ReservationId);
        ViewData["ReviewId"] = id;
        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> CreateReview(string? id, CreateReviewDto createReviewDto)
    {
        var isEdit = !string.IsNullOrEmpty(id);
        List<ResultReservationDto>? allReservations = null;

        if (!Enum.IsDefined(createReviewDto.Status))
            ModelState.AddModelError(nameof(createReviewDto.Status), "Geçersiz moderasyon durumu seçildi.");

        if (!isEdit && !string.IsNullOrWhiteSpace(createReviewDto.ReservationId))
        {
            allReservations = await _reservationService.GetAllReservationsAsync();
            var selectedReservation = allReservations.FirstOrDefault(r => r.Id == createReviewDto.ReservationId);

            if (selectedReservation is null)
            {
                ModelState.AddModelError(nameof(createReviewDto.ReservationId), "Seçilen rezervasyon kaydı bulunamadı.");
            }
            else
            {
                if (!IsReviewableReservation(selectedReservation))
                    ModelState.AddModelError(nameof(createReviewDto.ReservationId), "Yalnızca tamamlanmış rezervasyonlar için değerlendirme eklenebilir.");

                if (selectedReservation.CustomerId != createReviewDto.CustomerId)
                    ModelState.AddModelError(nameof(createReviewDto.CustomerId), "Seçilen müşteri bu rezervasyonla eşleşmiyor.");

                if (selectedReservation.HouseId != createReviewDto.HouseId)
                    ModelState.AddModelError(nameof(createReviewDto.HouseId), "Seçilen konaklama bu rezervasyonla eşleşmiyor.");
            }
        }

        if (!ModelState.IsValid)
        {
            await PopulateSelectionListsAsync(
                isEdit: isEdit,
                selectedHouseId: isEdit ? createReviewDto.HouseId : null,
                selectedCustomerId: isEdit ? createReviewDto.CustomerId : null,
                selectedReservationId: isEdit ? createReviewDto.ReservationId : null,
                preloadedReservations: allReservations);
            ViewData["ReviewId"] = id;
            return View(createReviewDto);
        }

        if (!isEdit)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            TempData["SuccessMessage"] = "Değerlendirme başarıyla eklendi.";
        }
        else
        {
            var existing = await _reviewService.GetByIdReviewAsync(id!);
            if (existing is null)
                return NotFound();

            var updateDto = _mapper.Map<UpdateReviewDto>(createReviewDto);
            updateDto.Id = id!;

            updateDto.HouseId = existing.HouseId;
            updateDto.CustomerId = existing.CustomerId;
            updateDto.ReservationId = existing.ReservationId;

            var isUpdated = await _reviewService.UpdateReviewAsync(updateDto);
            if (!isUpdated)
                return NotFound();

            TempData["SuccessMessage"] = "Değerlendirme başarıyla güncellendi.";
        }

        return RedirectToAction("ReviewList");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteReview(string id)
    {
        var isDeleted = await _reviewService.DeleteReviewAsync(id);
        if (!isDeleted)
            return NotFound();

        TempData["SuccessMessage"] = "Değerlendirme başarıyla silindi.";
        return RedirectToAction("ReviewList");
    }

    public async Task<IActionResult> ReviewList()
    {
        var values = await _reviewService.GetAllReviewsAsync();
        return View(values);
    }

    private static bool IsReviewableReservation(ResultReservationDto reservation) =>
        reservation.Status == ReservationStatus.Completed;

    private async Task PopulateSelectionListsAsync(
        bool isEdit,
        string? selectedHouseId = null,
        string? selectedCustomerId = null,
        string? selectedReservationId = null,
        List<ResultReservationDto>? preloadedReservations = null)
    {
        var allReservations = preloadedReservations ?? await _reservationService.GetAllReservationsAsync();

        var candidateReservations = isEdit
            ? allReservations.Where(r => !string.IsNullOrEmpty(selectedReservationId) && r.Id == selectedReservationId).ToList()
            : allReservations.Where(IsReviewableReservation).ToList();

        var eligibleCustomerIds = candidateReservations
            .Select(r => r.CustomerId)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToHashSet();

        var allCustomers = await _customerService.GetAllCustomersAsync();
        var filteredCustomers = allCustomers
            .Where(c => isEdit
                ? !string.IsNullOrEmpty(selectedCustomerId) && c.Id == selectedCustomerId
                : c.IsActive && eligibleCustomerIds.Contains(c.Id))
            .OrderBy(c => c.FirstName)
            .ThenBy(c => c.LastName)
            .ToList();

        var filteredCustomerIds = filteredCustomers.Select(c => c.Id).ToHashSet();

        var filteredReservations = (isEdit
                ? candidateReservations
                : candidateReservations.Where(r => filteredCustomerIds.Contains(r.CustomerId)))
            .OrderByDescending(r => r.CheckInDate)
            .ThenByDescending(r => r.CreatedAt)
            .ToList();

        ViewData["CustomerOptions"] = filteredCustomers;
        ViewData["ReservationOptions"] = filteredReservations;

        // Yeni kayıtta ev seçenekleri rezervasyonlardaki HouseId/HouseTitle üzerinden türetilir.
        // Düzenleme modunda ilgili rezervasyon kaydı yoksa ev başlığını göstermek için fallback olarak yüklenir.
        if (isEdit && !string.IsNullOrEmpty(selectedHouseId) && !filteredReservations.Any(r => r.HouseId == selectedHouseId))
        {
            var houses = await _houseService.GetAllHousesAsync();
            ViewData["HouseOptions"] = houses.Where(h => h.Id == selectedHouseId).ToList();
        }
        else
        {
            ViewData["HouseOptions"] = new List<ResultHouseDto>();
        }
    }
}