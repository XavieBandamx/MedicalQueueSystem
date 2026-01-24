using MedicalQueueSystem.BLL.Clinics;
using MedicalQueueSystem.BLL.Doctors;
using MedicalQueueSystem.BLL.Exceptions;
using MedicalQueueSystem.BLL.Queues;
using MedicalQueueSystem.BLL.Tickets;
using MedicalQueueSystem.Entity.Models;
using MedicalQueueSystem.Web.Hubs;
using MedicalQueueSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace MedicalQueueSystem.Web.Controllers;

public sealed class DoctorController : Controller
{
    private readonly ITicketService _ticketService;
    private readonly IQueueService _queueService;
    private readonly IQueueStateService _queueStateService;
    private readonly IHubContext<QueueHub> _hub;
    private readonly IDoctorService _doctorService;
    private readonly IClinicService _clinicService;

    public DoctorController(
        ITicketService ticketService,
        IQueueService queueService,
        IQueueStateService queueStateService,
        IHubContext<QueueHub> hub,
        IDoctorService doctorService,
        IClinicService clinicService)
    {
        _ticketService = ticketService;
        _queueService = queueService;
        _queueStateService = queueStateService;
        _hub = hub;
        _doctorService = doctorService;
        _clinicService = clinicService;
    }

    [HttpGet]
    public async Task<IActionResult> Panel(Guid queueId, Guid doctorId)
    {
        var state = await _queueStateService.GetQueueStateAsync(queueId);
        var waiting = await _ticketService.GetWaitingTicketsAsync(queueId, 20);

        var vm = new DoctorPanelViewModel
        {
            QueueId = queueId,
            DoctorId = doctorId,
            CurrentTicketId = state.CurrentTicketId,
            CurrentTicket = state.CurrentTicket,
            Waiting = waiting
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Accept(Guid ticketId, Guid queueId, Guid doctorId)
    {
        try
        {
            await _queueService.AcceptTicketAsync(ticketId, doctorId);
            await BroadcastQueueUpdated(queueId);
        }
        catch (BusinessException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Panel), new { queueId, doctorId });
    }

    [HttpPost]
    public async Task<IActionResult> Finish(Guid queueId, Guid doctorId)
    {
        try
        {
            var state = await _queueStateService.GetQueueStateAsync(queueId);
            if (state.CurrentTicketId is null)
                return RedirectToAction(nameof(Panel), new { queueId, doctorId });

            await _queueService.FinishTicketAsync(state.CurrentTicketId.Value);
            await BroadcastQueueUpdated(queueId);
        }
        catch (BusinessException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Panel), new { queueId, doctorId });
    }

    private async Task BroadcastQueueUpdated(Guid queueId)
    {
        var state = await _queueStateService.GetQueueStateAsync(queueId);

        await _hub.Clients.Group($"queue:{queueId}")
            .SendAsync("QueueUpdated", new
            {
                queueId = state.QueueId,
                currentTicketId = state.CurrentTicketId,
                currentTicket = state.CurrentTicket,
                nextTickets = state.NextTickets
            });
    }
}