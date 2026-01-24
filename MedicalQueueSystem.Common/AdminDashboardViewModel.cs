namespace MedicalQueueSystem.Common;
public sealed class AdminDashboardViewModel
{
    public int TotalClinics { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalTicketsToday { get; set; }
    public int TotalUsers { get; set; }
    public IEnumerable<MedicalQueueSystem.Entity.Models.Clinic> Clinics { get; set; } = new List<MedicalQueueSystem.Entity.Models.Clinic>();
}