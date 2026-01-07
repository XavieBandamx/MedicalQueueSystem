using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.Web.ViewModels;

public sealed class DoctorPanelViewModel
{
    public Guid QueueId { get; set; }
    public Guid DoctorId { get; set; }

    public Guid? CurrentTicketId { get; set; }
    public string? CurrentTicket { get; set; }

    public IReadOnlyList<Ticket> Waiting { get; set; } = Array.Empty<Ticket>();
}
