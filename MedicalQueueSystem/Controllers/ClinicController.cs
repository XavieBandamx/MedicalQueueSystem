using MedicalQueueSystem.BLL.Clinics;
using MedicalQueueSystem.Entity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class ClinicController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly IClinicService _clinicService;

    public ClinicController(IClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            return View(new Clinic());
        }
        catch
        {
            SetError("No se pudo cargar el formulario de clínica.");
            return RedirectToAction("Index", "Admin");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Clinic clinic)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                SetError("Revisa los campos marcados.");
                return View(clinic);
            }

            await _clinicService.CreateClinicAsync(clinic);
            SetSuccess("Clínica creada correctamente.");
            return RedirectToAction("Index", "Admin");
        }
        catch
        {
            SetError("No se pudo crear la clínica.");
            return RedirectToAction("Index", "Admin");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                SetError("Clínica inválida.");
                return RedirectToAction("Index", "Admin");
            }

            var clinic = await _clinicService.GetClinicByIdAsync(id);
            if (clinic is null)
            {
                SetError("No se encontró la clínica.");
                return RedirectToAction("Index", "Admin");
            }

            return View(clinic);
        }
        catch
        {
            SetError("No se pudo cargar la clínica.");
            return RedirectToAction("Index", "Admin");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Clinic clinic)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                SetError("Revisa los campos marcados.");
                return View(clinic);
            }

            await _clinicService.UpdateClinicAsync(clinic);
            SetSuccess("Clínica actualizada correctamente.");
            return RedirectToAction("Index", "Admin");
        }
        catch
        {
            SetError("No se pudo actualizar la clínica.");
            return RedirectToAction("Index", "Admin");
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
                SetError("Clínica inválida.");
                return RedirectToAction("Index", "Admin");
            }

            await _clinicService.DeleteClinicAsync(id);
            SetSuccess("Clínica eliminada correctamente.");
            return RedirectToAction("Index", "Admin");
        }
        catch
        {
            SetError("No se pudo eliminar la clínica.");
            return RedirectToAction("Index", "Admin");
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
