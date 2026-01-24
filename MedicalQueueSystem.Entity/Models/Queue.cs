namespace MedicalQueueSystem.Entity.Models;

public sealed class Queue
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid ClinicId { get; set; }
    public Guid ServiceTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Prefix { get; set; } = "A";
    public int CurrentNumber { get; set; }
}
