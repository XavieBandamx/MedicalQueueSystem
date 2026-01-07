namespace MedicalQueueSystem.Entity.Models;

public sealed class DoctorQueue
{
    public Guid DoctorId { get; set; }
    public Guid QueueId { get; set; }
}
