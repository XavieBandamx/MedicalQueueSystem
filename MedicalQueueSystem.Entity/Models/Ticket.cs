using MedicalQueueSystem.Entity.Enums;

namespace MedicalQueueSystem.Entity.Models;

public sealed class Ticket
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid QueueId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;
    public TicketStatus Status { get; set; }

    public int Priority { get; set; }

    public string? PatientName { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? CalledAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}
