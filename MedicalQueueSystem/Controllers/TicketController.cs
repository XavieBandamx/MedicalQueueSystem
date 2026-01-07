using MedicalQueueSystem.BLL.Abstractions;
using MedicalQueueSystem.Entity.Models;
using MedicalQueueSystem.Web.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace MedicalQueueSystem.Web.Controllers;

public sealed class TicketController : Controller
{
    private readonly ITicketService _ticketService;
    private readonly IQueueStateService _queueStateService;
    private readonly IHubContext<QueueHub> _hub;

    public TicketController(
        ITicketService ticketService,
        IQueueStateService queueStateService,
        IHubContext<QueueHub> hub)
    {
        _ticketService = ticketService;
        _queueStateService = queueStateService;
        _hub = hub;
    }

    [HttpGet]
    public IActionResult Kiosk(Guid queueId)
    {
        ViewBag.QueueId = queueId;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid queueId, string? patientName)
    {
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

        return RedirectToAction(nameof(Success), new { ticketNumber = ticket.TicketNumber });
    }

    [HttpGet]
    public IActionResult Success(string ticketNumber, Guid queueId)
    {
        ViewBag.TicketNumber = ticketNumber;
        ViewBag.QueueId = queueId;
        return View();
    }

}
