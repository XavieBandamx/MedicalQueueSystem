using MedicalQueueSystem.Entity.Base;

namespace MedicalQueueSystem.Entity.Models;

public sealed class TicketAssignment
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid TicketId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime JoinedAt { get; set; }
}
