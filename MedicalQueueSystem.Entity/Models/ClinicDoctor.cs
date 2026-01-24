namespace MedicalQueueSystem.Entity.Models;

public sealed class ClinicDoctor
{
    public Guid ClinicId { get; set; }
    public Guid DoctorId { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}