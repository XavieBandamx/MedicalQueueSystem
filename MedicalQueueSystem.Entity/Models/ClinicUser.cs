namespace MedicalQueueSystem.Entity.Models;

public sealed class ClinicUser
{
    public Guid ClinicId { get; set; }
    public Guid UserId { get; set; }
    public bool IsActive { get; set; }
    public DateTime AssignedAt { get; set; }
}
