using MedicalQueueSystem.BLL.Users;
using MedicalQueueSystem.Common.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class UsersController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var users = await _userService.GetAllAsync();
            return View(users);
        }
        catch
        {
            SetError("No se pudieron cargar los usuarios.");
            return RedirectToAction("Index", "Admin");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            return View();
        }
        catch
        {
            SetError("No se pudo cargar la pantalla de creación.");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserRequestDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                SetError("Revisa los campos del formulario.");
                return View(model);
            }

            var created = await _userService.CreateAsync(model);
            if (created is null)
            {
                SetError("No se pudo crear el usuario.");
                return RedirectToAction("Index");
            }

            SetSuccess("Usuario creado correctamente.");
            return RedirectToAction("Index");
        }
        catch
        {
            SetError("Ocurrió un error al crear el usuario.");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                SetError("Usuario inválido.");
                return RedirectToAction("Index");
            }

            var user = await _userService.GetByIdAsync(id);
            if (user is null)
            {
                SetError("No se encontró el usuario.");
                return RedirectToAction("Index");
            }

            var model = new UpdateUserRequestDto
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                PictureUrl = user.PictureUrl
            };

            return View(model);
        }
        catch
        {
            SetError("No se pudo cargar la edición del usuario.");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateUserRequestDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                SetError("Revisa los campos del formulario.");
                return View(model);
            }

            var updated = await _userService.UpdateAsync(model);
            if (updated is null)
            {
                SetError("No se pudo actualizar el usuario.");
                return RedirectToAction("Index");
            }

            SetSuccess("Usuario actualizado correctamente.");
            return RedirectToAction("Index");
        }
        catch
        {
            SetError("Ocurrió un error al actualizar el usuario.");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Disable(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                SetError("Usuario inválido.");
                return RedirectToAction("Index");
            }

            var ok = await _userService.DisableAsync(id);
            if (!ok)
            {
                SetError("No se pudo deshabilitar el usuario.");
                return RedirectToAction("Index");
            }

            SetSuccess("Usuario deshabilitado correctamente.");
            return RedirectToAction("Index");
        }
        catch
        {
            SetError("Ocurrió un error al deshabilitar el usuario.");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                SetError("Usuario inválido.");
                return RedirectToAction("Index");
            }

            var ok = await _userService.DeleteAsync(id);
            if (!ok)
            {
                SetError("No se pudo eliminar el usuario.");
                return RedirectToAction("Index");
            }

            SetSuccess("Usuario eliminado correctamente.");
            return RedirectToAction("Index");
        }
        catch
        {
            SetError("Ocurrió un error al eliminar el usuario.");
            return RedirectToAction("Index");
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
