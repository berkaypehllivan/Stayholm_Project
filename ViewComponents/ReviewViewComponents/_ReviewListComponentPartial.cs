using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewListComponentPartial : Controller
    {
        private readonly IReviewService _reviewService;

        public _ReviewListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> InvokeAsync()
        {
            var value = await _reviewService.GetAllReviewsAsync();
            return View(value);
        }
    }
}
