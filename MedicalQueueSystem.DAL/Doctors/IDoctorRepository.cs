using MedicalQueueSystem.Entity.Models;
using System.Data;
namespace MedicalQueueSystem.DAL.Doctors;
public interface IDoctorRepository
{
    Task<IEnumerable<Doctor>> GetAllAsync();
    Task<IEnumerable<Doctor>> GetByClinicIdAsync(Guid clinicId);
    Task<Doctor?> GetByIdAsync(Guid id);
    Task<Doctor?> GetByLicenseAsync(string licenseNumber);
    Task<Guid> CreateAsync(Doctor doctor, Guid clinicId);
    Task<bool> UpdateAsync(Doctor doctor);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> AssignToClinicAsync(Guid doctorId, Guid clinicId);
    Task<bool> RemoveFromClinicAsync(Guid doctorId, Guid clinicId);

    Task<Doctor?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<int> InsertAsync(Doctor doctor, IDbConnection conn, IDbTransaction? tx = null);
}