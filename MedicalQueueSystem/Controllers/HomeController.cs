using MedicalQueueSystem.BLL.Home;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MedicalQueueSystem.Web.Controllers;

[Authorize(Roles = "Doctor")]
public sealed class HomeController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly IHomeService _homeService;

    public HomeController(IHomeService homeService)
    {
        _homeService = homeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var userIdValue = User.FindFirstValue("UserId");
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                SetError("Tu sesión no es válida. Inicia sesión de nuevo.");
                return RedirectToAction("Login", "Account");
            }

            var model = await _homeService.GetDoctorHomeAsync(userId);
            if (model.Clinic is null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                SetError("No tienes una clínica asignada. Contacta al administrador.");
                return RedirectToAction("Login", "Account");
            }

            return View(model);
        }
        catch
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            SetError("No se pudo cargar tu panel. Intenta iniciar sesión de nuevo.");
            return RedirectToAction("Login", "Account");
        }
    }

    private void SetError(string message)
    {
        TempData[NotificationTypeKey] = "error";
        TempData[NotificationMessageKey] = message;
    }
}
