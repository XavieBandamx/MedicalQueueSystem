namespace MedicalQueueSystem.Web.ViewModels;

public sealed class QueueDisplayViewModel
{
    public Guid QueueId { get; set; }
    public string QueueName { get; set; } = string.Empty;

    public string? CurrentTicket { get; set; }
    public List<string> NextTickets { get; set; } = new();
}
