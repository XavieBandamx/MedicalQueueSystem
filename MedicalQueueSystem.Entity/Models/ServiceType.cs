using MedicalQueueSystem.Entity.Base;

namespace MedicalQueueSystem.Entity.Models;

public sealed class ServiceType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
