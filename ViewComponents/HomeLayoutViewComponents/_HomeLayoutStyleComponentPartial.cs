using Microsoft.AspNetCore.Mvc;

public class _HomeLayoutStyleComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
