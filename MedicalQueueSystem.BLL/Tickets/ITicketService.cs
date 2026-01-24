using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Tickets;
public interface ITicketService
{
    Task<int> GetTodayCountAsync();
    Task<Ticket> CreateTicketAsync(Guid queueId, string? patientName, string? notes);
    Task<IReadOnlyList<Ticket>> GetWaitingTicketsAsync(Guid queueId, int take);
}
