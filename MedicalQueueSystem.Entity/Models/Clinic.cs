using MedicalQueueSystem.Entity.Base;

namespace MedicalQueueSystem.Entity.Models;

public sealed class Clinic
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
}