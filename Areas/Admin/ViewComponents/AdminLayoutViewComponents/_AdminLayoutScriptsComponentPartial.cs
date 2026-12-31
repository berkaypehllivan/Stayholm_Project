using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Areas.Admin.ViewComponents.AdminLayoutViewComponents;

public class _AdminLayoutScriptsComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
