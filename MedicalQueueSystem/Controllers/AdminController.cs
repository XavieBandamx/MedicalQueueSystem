using MedicalQueueSystem.BLL.Admin;
using MedicalQueueSystem.BLL.Clinics;
using MedicalQueueSystem.BLL.Doctors;
using MedicalQueueSystem.BLL.Tickets;
using MedicalQueueSystem.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly IAdminService _adminService;
    private readonly IClinicService _clinicService;
    private readonly IDoctorService _doctorService;
    private readonly ITicketService _ticketService;

    public AdminController(
        IAdminService adminService,
        IClinicService clinicService,
        IDoctorService doctorService,
        ITicketService ticketService)
    {
        _adminService = adminService;
        _clinicService = clinicService;
        _doctorService = doctorService;
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var clinics = await _clinicService.GetAllClinicsAsync();
            var doctors = await _doctorService.GetAllAsync();

            var model = new AdminDashboardViewModel
            {
                TotalClinics = clinics.Count(),
                TotalDoctors = doctors.Count(),
                TotalTicketsToday = await _ticketService.GetTodayCountAsync(),
                Clinics = clinics
            };

            return View(model);
        }
        catch
        {
            SetError("No se pudo cargar el panel de administración.");
            return RedirectToAction("Login", "Account");
        }
    }

    private void SetError(string message)
    {
        TempData[NotificationTypeKey] = "error";
        TempData[NotificationMessageKey] = message;
    }
}
