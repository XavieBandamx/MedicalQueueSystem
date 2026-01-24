using MedicalQueueSystem.BLL.Clinics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class ClinicUsersController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly IClinicUserService _clinicUserService;

    public ClinicUsersController(IClinicUserService clinicUserService)
    {
        _clinicUserService = clinicUserService;
    }

    [HttpGet]
    public async Task<IActionResult> Management(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                SetError("Clínica inválida.");
                return RedirectToAction("Index", "Admin");
            }

            var model = await _clinicUserService.GetManagementAsync(id);
            if (model is null)
            {
                SetError("No se encontró la clínica o no se pudo cargar la gestión.");
                return RedirectToAction("Index", "Admin");
            }

            return View(model);
        }
        catch
        {
            SetError("Ocurrió un error al cargar la gestión de médicos.");
            return RedirectToAction("Index", "Admin");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(Guid clinicId, Guid userId)
    {
        try
        {
            if (clinicId == Guid.Empty || userId == Guid.Empty)
            {
                SetError("Datos inválidos para asignación.");
                return RedirectToAction("Index", "Admin");
            }

            await _clinicUserService.AssignAsync(clinicId, userId);
            SetSuccess("Médico asignado correctamente.");
            return RedirectToAction("Management", new { id = clinicId });
        }
        catch
        {
            SetError("No se pudo asignar el médico.");
            return RedirectToAction("Management", new { id = clinicId });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unassign(Guid clinicId, Guid userId)
    {
        try
        {
            if (clinicId == Guid.Empty || userId == Guid.Empty)
            {
                SetError("Datos inválidos para desasignación.");
                return RedirectToAction("Index", "Admin");
            }

            await _clinicUserService.UnassignAsync(clinicId, userId);
            SetSuccess("Médico desasignado correctamente.");
            return RedirectToAction("Management", new { id = clinicId });
        }
        catch
        {
            SetError("No se pudo desasignar el médico.");
            return RedirectToAction("Management", new { id = clinicId });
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
