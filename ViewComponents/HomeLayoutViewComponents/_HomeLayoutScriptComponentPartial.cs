using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.ViewComponents.HomeLayoutViewComponents;

public class _HomeLayoutNavbarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
