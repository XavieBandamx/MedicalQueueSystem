using MedicalQueueSystem.BLL.Auth;
using MedicalQueueSystem.BLL.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MedicalQueueSystem.Web.Controllers;

[AllowAnonymous]
public sealed class AccountController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    public AccountController(IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        try
        {
            return View();
        }
        catch
        {
            SetError("Ocurrió un error al cargar la pantalla de acceso.");
            return View();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password)
    {
        try
        {
            var user = await _authService.AuthenticateAsync(username, password);

            if (user is null)
            {
                SetError("Usuario o contraseña incorrectos.");
                return View();
            }

            if (!user.IsActive)
            {
                SetError("Tu cuenta está deshabilitada. Contacta al administrador.");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            SetSuccess($"Bienvenido, {user.Name}.");

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }
        catch
        {
            SetError("No se pudo iniciar sesión. Intenta de nuevo.");
            return View();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        try
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            SetSuccess("Sesión cerrada correctamente.");
            return RedirectToAction("Login");
        }
        catch
        {
            SetError("No se pudo cerrar sesión.");
            return RedirectToAction("Login");
        }
    }

    private void SetSuccess(string message)
    {
        TempData[NotificationTypeKey] = "success";
        TempData[NotificationMessageKey] = message;
    }

    private void SetError(string message)
    {
        TempData[NotificationTypeKey] = "error";
        TempData[NotificationMessageKey] = message;
    }
}
