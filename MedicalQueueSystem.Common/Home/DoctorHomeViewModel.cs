using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.Common.Home;

public sealed class DoctorHomeViewModel
{
    public Clinic? Clinic { get; set; }
    public Guid? QueueId { get; set; }
    public Guid DoctorId { get; set; }
}