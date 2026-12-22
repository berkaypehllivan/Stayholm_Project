using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities.Enum;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Controllers;

public class ReviewController : Controller
{
    private readonly IReviewService _reviewService;
    private readonly IMapper _mapper;
    public ReviewController(IMapper mapper, IReviewService reviewService)
    {
        _mapper = mapper;
        _reviewService = reviewService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateReview(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return View(new CreateReviewDto { Status = ReviewStatus.Pending, IsActive = true });

        var existing = await _reviewService.GetByIdReviewAsync(id);
        if (existing is null)
            return NotFound();

        var model = _mapper.Map<CreateReviewDto>(existing);
        ViewData["ReviewId"] = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateReview(string? id, CreateReviewDto createReviewDto)
    {
        if (!Enum.IsDefined(createReviewDto.Status))
            ModelState.AddModelError(nameof(createReviewDto.Status), "Geçersiz moderasyon durumu seçildi.");

        if (!ModelState.IsValid)
        {
            ViewData["ReviewId"] = id;
            return View(createReviewDto);
        }

        if (string.IsNullOrEmpty(id))
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            TempData["SuccessMessage"] = "Değerlendirme başarıyla eklendi.";
        }
        else
        {
            var updateDto = _mapper.Map<UpdateReviewDto>(createReviewDto);
            updateDto.Id = id;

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
}