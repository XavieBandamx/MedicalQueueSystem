using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Clinics;
public interface IClinicService
{
    Task<IEnumerable<Clinic>> GetAllClinicsAsync();
    Task<Clinic?> GetClinicByIdAsync(Guid id);
    Task CreateClinicAsync(Clinic clinic);
    Task UpdateClinicAsync(Clinic clinic);
    Task DeleteClinicAsync(Guid id);
}