using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.Common.Clinics;

public sealed class ClinicDoctorManagementViewModel
{
    public Clinic? Clinic { get; set; }
    public IEnumerable<User>? AssignedDoctors { get; set; }
    public IEnumerable<User>? AvailableDoctors { get; set; }
}
