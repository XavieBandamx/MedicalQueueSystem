namespace MedicalQueueSystem.BLL.Queues;
public interface IQueueService
{
    Task AcceptTicketAsync(Guid ticketId, Guid doctorId);

    Task FinishTicketAsync(Guid ticketId);
}
