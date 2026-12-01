using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.ViewComponents.AdminLayoutViewComponents;

public class AdminLayoutStyleComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
