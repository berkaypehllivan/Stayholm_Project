using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class HomeController : AdminBaseController
{
    private readonly IDashboardService _dashboardService;

    public HomeController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index() => View(await _dashboardService.GetDashboardAsync());
}
