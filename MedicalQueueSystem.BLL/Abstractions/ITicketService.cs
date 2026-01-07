using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.BLL.Abstractions;

public interface ITicketService
{
    Task<Ticket> CreateTicketAsync(Guid queueId, string? patientName, string? notes);

    Task<IReadOnlyList<Ticket>> GetWaitingTicketsAsync(Guid queueId, int take);
}
