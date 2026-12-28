using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Controllers;

[AllowAnonymous]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    [Route("Error/{code:int}")]
    public IActionResult Status(int code, [FromQuery] string? returnUrl = null)
    {
        if (code is < 400 or > 599)
            code = StatusCodes.Status404NotFound;

        Response.StatusCode = code;

        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var reExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

        var rawReturnUrl = returnUrl ?? (reExecuteFeature is not null
            ? $"{reExecuteFeature.OriginalPathBase}{reExecuteFeature.OriginalPath}{reExecuteFeature.OriginalQueryString}"
            : null);

        var safeReturnUrl = !string.IsNullOrWhiteSpace(rawReturnUrl)
            && Url.IsLocalUrl(rawReturnUrl)
            && !rawReturnUrl.StartsWith("/Error", StringComparison.OrdinalIgnoreCase)
                ? rawReturnUrl
                : null;

        var userName = User.Identity?.IsAuthenticated == true
            ? (User.Identity.Name ?? "Authenticated")
            : "Anonymous";

        if (exceptionFeature is not null)
        {
            _logger.LogError(
                exceptionFeature.Error,
                "İşlenmeyen sunucu hatası. Yol: {Path}, Kullanıcı: {User}",
                exceptionFeature.Path,
                userName);
        }
        else if (reExecuteFeature is not null)
        {
            _logger.LogWarning(
                "HTTP {StatusCode} hatası. Yol: {Path}, Kullanıcı: {User}",
                code,
                reExecuteFeature.OriginalPath,
                userName);
        }
        else if (code is StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden)
        {
            _logger.LogWarning(
                "HTTP {StatusCode} erişim engellendi. ReturnUrl: {ReturnUrl}, Kullanıcı: {User}",
                code,
                safeReturnUrl,
                userName);
        }

        ViewData["ErrorCode"] = code;
        ViewData["ReturnUrl"] = safeReturnUrl;

        if (code is StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden)
            return View("AccessDenied");

        if (code == StatusCodes.Status404NotFound)
            return View("PageNotFound");

        var (title, description, icon) = code switch
        {
            StatusCodes.Status400BadRequest => (
                "Geçersiz istek",
                "Gönderilen bilgiler doğrulanamadı veya oturum güvenlik anahtarı geçersiz. Lütfen sayfayı yenileyip tekrar deneyin.",
                "circle-alert"),
            StatusCodes.Status405MethodNotAllowed => (
                "Bu adres doğrudan açılamıyor",
                "Ulaşmaya çalıştığınız işlem yalnızca uygulama içindeki güvenli form gönderimleriyle çalıştırılabilir.",
                "ban"),
            StatusCodes.Status408RequestTimeout => (
                "İstek zaman aşımına uğradı",
                "Sunucu belirlenen sürede yanıt veremedi. Bağlantınızı kontrol edip tekrar deneyin.",
                "clock"),
            StatusCodes.Status503ServiceUnavailable => (
                "Hizmet geçici olarak kullanılamıyor",
                "Sistem şu anda bakım veya yoğunluk nedeniyle yanıt veremiyor. Lütfen kısa süre sonra tekrar deneyin.",
                "server"),
            _ => (
                "Beklenmeyen bir hata oluştu",
                "İşleminiz şu anda tamamlanamıyor. Lütfen kısa bir süre sonra tekrar deneyin.",
                "triangle-alert")
        };

        ViewData["ErrorTitle"] = title;
        ViewData["ErrorDescription"] = description;
        ViewData["ErrorIcon"] = icon;

        return View("ServerError");
    }
}