using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.ViewComponents.AdminLayoutViewComponents;

public class _AdminLayoutNavbarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
