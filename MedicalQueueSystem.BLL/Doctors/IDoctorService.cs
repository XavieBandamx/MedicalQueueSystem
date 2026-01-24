using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Doctors;
public interface IDoctorService
{
    Task<IEnumerable<Doctor>> GetAllAsync();
    Task<IEnumerable<Doctor>> GetDoctorsByClinicAsync(Guid clinicId);
    Task<Doctor?> GetByIdAsync(Guid id);
    Task<Doctor?> GetByLicenseAsync(string licenseNumber);
    Task<Guid> CreateDoctorAsync(Doctor doctor, Guid clinicId);
    Task<bool> UpdateDoctorAsync(Doctor doctor);
    Task<bool> DeleteDoctorAsync(Guid id);
    Task<bool> DeleteDoctorFromClinicAsync(Guid doctorId, Guid clinicId);

}