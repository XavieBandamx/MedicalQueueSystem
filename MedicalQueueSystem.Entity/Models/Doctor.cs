using MedicalQueueSystem.Entity.Base;

namespace MedicalQueueSystem.Entity.Models;

public sealed class Doctor
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Name { get; set; } = string.Empty;
    public string? Specialty { get; set; }
    public bool IsActive { get; set; }
    public string? LicenseNumber { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Biography { get; set; }
    public string? PictureUrl { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}