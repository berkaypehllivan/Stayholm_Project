using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.ViewComponents.CategoryViewComponents;

public class _CategoryListScriptsComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
