using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.ViewModels;

namespace MYAcademy_StayholmProject.Controllers;

[AllowAnonymous]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ErrorController : Controller
{
    private static readonly char[] UrlTerminators = ['?', '#'];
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

        var requestPath = reExecuteFeature?.OriginalPath ?? exceptionFeature?.Path;
        var rawReturnUrl = returnUrl ?? (reExecuteFeature is not null
            ? $"{reExecuteFeature.OriginalPathBase}{reExecuteFeature.OriginalPath}{reExecuteFeature.OriginalQueryString}"
            : exceptionFeature?.Path);

        var safeReturnUrl = IsSafeReturnUrl(rawReturnUrl) ? rawReturnUrl : null;
        var isAdminContext = StartsWithSegment(requestPath ?? safeReturnUrl, "/Admin");
        var isAuthenticated = User.Identity?.IsAuthenticated == true;

        LogError(code, exceptionFeature, reExecuteFeature, safeReturnUrl, isAuthenticated);

        var model = code switch
        {
            StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden
                => BuildAccessDeniedModel(code, isAuthenticated, isAdminContext, safeReturnUrl),
            StatusCodes.Status404NotFound
                => BuildNotFoundModel(isAuthenticated, isAdminContext, safeReturnUrl),
            _ => BuildGeneralErrorModel(code, isAuthenticated, isAdminContext, safeReturnUrl)
        };

        return View("Status", model);
    }

    private void LogError(
        int code,
        IExceptionHandlerPathFeature? exceptionFeature,
        IStatusCodeReExecuteFeature? reExecuteFeature,
        string? safeReturnUrl,
        bool isAuthenticated)
    {
        var userName = isAuthenticated
            ? (User.Identity?.Name ?? "Authenticated")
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
    }

    private ErrorPageViewModel BuildAccessDeniedModel(
        int code,
        bool isAuthenticated,
        bool isAdminContext,
        string? safeReturnUrl)
    {
        if (!isAuthenticated || code == StatusCodes.Status401Unauthorized)
        {
            return new ErrorPageViewModel
            {
                StatusCode = code,
                PageTitle = isAuthenticated ? "Oturum Doğrulaması Gerekli" : "Giriş Gerekli",
                Title = isAuthenticated ? "Oturum doğrulaması gerekiyor" : "Devam etmek için giriş yapın",
                Description = isAuthenticated
                    ? "Oturum süreniz dolmuş veya doğrulanamadı. Devam etmek için lütfen tekrar giriş yapın."
                    : "Bu adrese erişmek için önce hesabınızla oturum açmanız gerekiyor.",
                Icon = "lock",
                Tone = ErrorTone.Danger,
                ShowBackButton = false,
                PrimaryAction = new ErrorActionViewModel(
                    Text: isAuthenticated ? "Tekrar Giriş Yap" : "Giriş Yap",
                    Icon: "log-in",
                    Url: ResolveLoginUrl(safeReturnUrl))
            };
        }

        return new ErrorPageViewModel
        {
            StatusCode = code,
            PageTitle = "Erişim Engellendi",
            Title = "Bu sayfaya erişim izniniz yok",
            Description = "Bu içeriği görüntülemek için gerekli yetkiye sahip değilsiniz. Bir hata olduğunu düşünüyorsanız sistem yöneticinizle iletişime geçin.",
            Icon = "shield-alert",
            Tone = ErrorTone.Danger,
            ShowBackButton = true,
            PrimaryAction = ResolveHomeAction(isAdminContext)
        };
    }

    private ErrorPageViewModel BuildNotFoundModel(
        bool isAuthenticated,
        bool isAdminContext,
        string? safeReturnUrl)
    {
        return new ErrorPageViewModel
        {
            StatusCode = StatusCodes.Status404NotFound,
            PageTitle = "Sayfa Bulunamadı",
            Title = "Aradığınız sayfa bulunamadı",
            Description = "Bağlantı hatalı olabilir ya da aradığınız sayfa taşınmış veya kaldırılmış olabilir.",
            Icon = "compass",
            Tone = ErrorTone.Neutral,
            ShowBackButton = true,
            PrimaryAction = ResolveContextualAction(isAuthenticated, isAdminContext, safeReturnUrl)
        };
    }

    private ErrorPageViewModel BuildGeneralErrorModel(
        int code,
        bool isAuthenticated,
        bool isAdminContext,
        string? safeReturnUrl)
    {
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

        return new ErrorPageViewModel
        {
            StatusCode = code,
            PageTitle = title,
            Title = title,
            Description = description,
            Icon = icon,
            Tone = ErrorTone.Warning,
            ShowBackButton = code is StatusCodes.Status400BadRequest or StatusCodes.Status405MethodNotAllowed,
            PrimaryAction = ResolveContextualAction(isAuthenticated, isAdminContext, safeReturnUrl)
        };
    }

    private ErrorActionViewModel ResolveContextualAction(
        bool isAuthenticated,
        bool isAdminContext,
        string? safeReturnUrl)
    {
        if (isAdminContext && !isAuthenticated)
        {
            return new ErrorActionViewModel(
                Text: "Giriş Yap",
                Icon: "log-in",
                Url: ResolveLoginUrl(safeReturnUrl));
        }

        return ResolveHomeAction(isAdminContext);
    }

    // Projedeki gerçek Admin / UI ana sayfa controller-action isimlerine göre güncelle.
    private ErrorActionViewModel ResolveHomeAction(bool isAdminContext) =>
        isAdminContext
            ? new ErrorActionViewModel(
                Text: "Panele Dön",
                Icon: "layout-dashboard",
                Url: Url.Action("Index", "Dashboard", new { area = "Admin" }) ?? "/Admin")
            : new ErrorActionViewModel(
                Text: "Ana Sayfaya Dön",
                Icon: "house",
                Url: Url.Action("Index", "Home", new { area = "" }) ?? "/");

    private string ResolveLoginUrl(string? returnUrl) =>
        Url.Action("Login", "Account", new { area = "", returnUrl }) ?? "/Account/Login";

    private bool IsSafeReturnUrl(string? url) =>
        !string.IsNullOrWhiteSpace(url)
        && Url.IsLocalUrl(url)
        && !StartsWithSegment(url, "/Error");

    private static bool StartsWithSegment(string? url, string segment)
    {
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith('/'))
            return false;

        var terminatorIndex = url.IndexOfAny(UrlTerminators);
        var pathOnly = terminatorIndex >= 0 ? url[..terminatorIndex] : url;

        return new PathString(pathOnly).StartsWithSegments(segment, StringComparison.OrdinalIgnoreCase);
    }
}