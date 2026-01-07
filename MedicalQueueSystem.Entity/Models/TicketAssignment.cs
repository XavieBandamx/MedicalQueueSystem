using MedicalQueueSystem.Entity.Base;

namespace MedicalQueueSystem.Entity.Models;

public sealed class TicketAssignment : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime JoinedAt { get; set; }
}
