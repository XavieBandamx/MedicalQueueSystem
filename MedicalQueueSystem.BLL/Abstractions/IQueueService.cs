namespace MedicalQueueSystem.BLL.Abstractions;

public interface IQueueService
{
    Task AcceptTicketAsync(Guid ticketId, Guid doctorId);

    Task FinishTicketAsync(Guid ticketId);
}
