using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Controllers;

public class CategoryController : Controller
{
    public IActionResult CategoryList()
    {
        return View();
    }
}
