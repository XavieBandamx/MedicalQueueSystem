using MedicalQueueSystem.BLL.Abstractions;
using MedicalQueueSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

public sealed class ScreenController : Controller
{
    private readonly IQueueStateService _queueStateService;

    public ScreenController(IQueueStateService queueStateService)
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
            QueueName = "Consulta General",
            CurrentTicket = state.CurrentTicket,
            NextTickets = state.NextTickets
        };

        return View(vm);
    }
}
