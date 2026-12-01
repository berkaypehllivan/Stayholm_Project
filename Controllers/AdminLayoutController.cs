using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Controllers;

public class AdminLayoutController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
