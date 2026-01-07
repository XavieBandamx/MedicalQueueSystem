namespace MedicalQueueSystem.Common.DTOs;

public sealed class QueueStateDto
{
    public Guid QueueId { get; set; }
    public Guid? CurrentTicketId { get; set; }
    public string? CurrentTicket { get; set; }
    public List<string> NextTickets { get; set; } = new();
}
