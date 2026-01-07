using MedicalQueueSystem.Entity.Base;

namespace MedicalQueueSystem.Entity.Models;

public sealed class Doctor : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Specialty { get; set; }

    public bool IsActive { get; set; }
}
