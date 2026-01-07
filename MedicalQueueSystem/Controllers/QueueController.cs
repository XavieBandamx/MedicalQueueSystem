using MedicalQueueSystem.BLL.Abstractions;
using MedicalQueueSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

public sealed class QueueController : Controller
{
    private readonly IQueueStateService _queueStateService;

    public QueueController(IQueueStateService queueStateService)
    {
        _queueStateService = queueStateService;
    }

    [HttpGet]
    public async Task<IActionResult> Display(Guid id)
    {
        var state = await _queueStateService.GetQueueStateAsync(id);

        var vm = new QueueDisplayViewModel
        {
            QueueId = id,
            QueueName = $"Queue {id}",
            CurrentTicket = state.CurrentTicket,
            NextTickets = state.NextTickets
        };

        return View(vm);
    }
}
