using MedicalQueueSystem.BLL.Home;
using MedicalQueueSystem.BLL.Queues;
using MedicalQueueSystem.BLL.Tickets;
using MedicalQueueSystem.Web.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace MedicalQueueSystem.Web.Controllers;

[Authorize(Roles = "Doctor")]
public sealed class TicketController : Controller
{
    private const string NotificationTypeKey = "Notification.Type";
    private const string NotificationMessageKey = "Notification.Message";

    private readonly ITicketService _ticketService;
    private readonly IQueueStateService _queueStateService;
    private readonly IHomeService _homeService;
    private readonly IQueueLookupService _queueLookupService;
    private readonly IHubContext<QueueHub> _hub;

    public TicketController(
        ITicketService ticketService,
        IQueueStateService queueStateService,
        IHomeService homeService,
        IQueueLookupService queueLookupService,
        IHubContext<QueueHub> hub)
    {
        _ticketService = ticketService;
        _queueStateService = queueStateService;
        _homeService = homeService;
        _queueLookupService = queueLookupService;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> Kiosk()
    {
        try
        {
            var userIdValue = User.FindFirstValue("UserId");
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                SetError("Sesión inválida. Inicia sesión nuevamente.");
                return RedirectToAction("Login", "Account");
            }

            var home = await _homeService.GetDoctorHomeAsync(userId);
            if (home.Clinic is null)
            {
                SetError("No tienes una clínica asignada. Contacta al administrador.");
                return RedirectToAction("Index", "Home");
            }

            var queueId = await _queueLookupService.GetDefaultQueueIdByClinicIdAsync(home.Clinic.Id);
            if (queueId is null || queueId.Value == Guid.Empty)
            {
                SetError("No hay una cola configurada para tu clínica. Contacta al administrador.");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.QueueId = queueId.Value;
            return View();
        }
        catch
        {
            SetError("No se pudo cargar el kiosko.");
            return RedirectToAction("Index", "Home");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid queueId, string? patientName)
    {
        try
        {
            if (queueId == Guid.Empty)
            {
                SetError("Cola inválida.");
                return RedirectToAction("Index", "Home");
            }

            var ticket = await _ticketService.CreateTicketAsync(queueId, patientName, notes: null);

            var state = await _queueStateService.GetQueueStateAsync(queueId);

            await _hub.Clients.Group($"queue:{queueId}")
                .SendAsync("QueueUpdated", new
                {
                    queueId = state.QueueId,
                    currentTicketId = state.CurrentTicketId,
                    currentTicket = state.CurrentTicket,
                    nextTickets = state.NextTickets
                });

            SetSuccess($"Turno generado: {ticket.TicketNumber}");
            return RedirectToAction(nameof(Success), new { ticketNumber = ticket.TicketNumber, queueId });
        }
        catch
        {
            SetError("No se pudo generar el turno.");
            return RedirectToAction("Index", "Home");
        }
    }

    [HttpGet]
    public IActionResult Success(string ticketNumber, Guid queueId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ticketNumber) || queueId == Guid.Empty)
            {
                SetError("Información de ticket inválida.");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.TicketNumber = ticketNumber;
            ViewBag.QueueId = queueId;
            return View();
        }
        catch
        {
            SetError("No se pudo cargar la pantalla de éxito.");
            return RedirectToAction("Index", "Home");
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
