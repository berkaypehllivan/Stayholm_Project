using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class AdminLayoutController : AdminBaseController
{
    public IActionResult Index()
    {
        return View();
    }
}
