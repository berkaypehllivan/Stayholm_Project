using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.ViewComponents.AdminLayoutViewComponents;

public class AdminLayoutSidebarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
