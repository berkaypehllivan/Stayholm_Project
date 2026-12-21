using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Controllers;

public class ReviewController : Controller
{
    private const string PendingStatus = "Beklemede";
    private const string ApprovedStatus = "Onaylandı";
    private const string RejectedStatus = "Reddedildi";

    private static readonly string[] AllowedStatuses =
    {
        PendingStatus,
        ApprovedStatus,
        RejectedStatus
    };

    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task<IActionResult> ReviewList()
    {
        var values = await _reviewService.GetAllReviewsAsync();
        return View(values);
    }

    [HttpGet]
    public IActionResult CreateReview()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
    {
        if (string.IsNullOrWhiteSpace(createReviewDto.Status))
        {
            createReviewDto.Status = PendingStatus;
            ModelState.Remove(nameof(createReviewDto.Status));
        }

        if (createReviewDto.CreatedDate == default)
        {
            createReviewDto.CreatedDate = DateTime.Now;
            ModelState.Remove(nameof(createReviewDto.CreatedDate));
        }

        if (string.IsNullOrWhiteSpace(createReviewDto.HouseId))
            ModelState.AddModelError(nameof(createReviewDto.HouseId), "Konaklama Id zorunludur.");

        if (string.IsNullOrWhiteSpace(createReviewDto.AppUserId))
            ModelState.AddModelError(nameof(createReviewDto.AppUserId), "Kullanıcı Id zorunludur.");

        if (string.IsNullOrWhiteSpace(createReviewDto.ReservationId))
            ModelState.AddModelError(nameof(createReviewDto.ReservationId), "Rezervasyon Id zorunludur.");

        var trimmedComment = (createReviewDto.Comment ?? "").Trim();
        if (string.IsNullOrWhiteSpace(trimmedComment))
            ModelState.AddModelError(nameof(createReviewDto.Comment), "Değerlendirme yorumu boş bırakılamaz.");
        else if (trimmedComment.Length > 1000)
            ModelState.AddModelError(nameof(createReviewDto.Comment), "Yorum en fazla 1000 karakter olabilir.");

        if (createReviewDto.Rating < 1 || createReviewDto.Rating > 5)
            ModelState.AddModelError(nameof(createReviewDto.Rating), "Puan 1 ile 5 arasında olmalıdır.");

        var normalizedStatus = NormalizeStatus(createReviewDto.Status);
        if (normalizedStatus is null)
            ModelState.AddModelError(nameof(createReviewDto.Status), "Geçersiz değerlendirme durumu.");

        if (!ModelState.IsValid)
            return View(createReviewDto);

        createReviewDto.HouseId = createReviewDto.HouseId.Trim();
        createReviewDto.AppUserId = createReviewDto.AppUserId.Trim();
        createReviewDto.ReservationId = createReviewDto.ReservationId.Trim();
        createReviewDto.Comment = trimmedComment;
        createReviewDto.Status = normalizedStatus;

        await _reviewService.CreateReviewAsync(createReviewDto);
        TempData["SuccessMessage"] = "Değerlendirme başarıyla eklendi.";
        return RedirectToAction(nameof(ReviewList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeReviewStatus(string id, string status)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest();

        var normalizedStatus = NormalizeStatus(status);
        if (normalizedStatus is null)
        {
            TempData["ErrorMessage"] = "Geçersiz durum bilgisi gönderildi.";
            return RedirectToAction(nameof(ReviewList));
        }

        var existing = await _reviewService.GetByIdReviewAsync(id);
        if (existing is null)
            return NotFound();

        var updateDto = new UpdateReviewDto
        {
            ReviewId = existing.ReviewId,
            HouseId = existing.HouseId,
            AppUserId = existing.AppUserId,
            ReservationId = existing.ReservationId,
            Comment = existing.Comment,
            Rating = existing.Rating,
            CreatedDate = existing.CreatedDate,
            Status = normalizedStatus
        };

        await _reviewService.UpdateReviewAsync(updateDto);
        TempData["SuccessMessage"] = $"Değerlendirme durumu \"{normalizedStatus}\" olarak güncellendi.";
        return RedirectToAction(nameof(ReviewList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest();

        var existing = await _reviewService.GetByIdReviewAsync(id);
        if (existing is null)
            return NotFound();

        await _reviewService.DeleteReviewAsync(id);
        TempData["SuccessMessage"] = "Değerlendirme kaydı silindi.";
        return RedirectToAction(nameof(ReviewList));
    }

    private static string NormalizeStatus(string status) =>
        AllowedStatuses.FirstOrDefault(x =>
            string.Equals(x, (status ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
}