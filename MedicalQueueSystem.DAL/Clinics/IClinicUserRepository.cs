using MedicalQueueSystem.Entity.Models;
using System.Data;

namespace MedicalQueueSystem.DAL.Clinics;

public interface IClinicUserRepository
{
    Task<IEnumerable<User>?> GetAssignedDoctorsAsync(Guid clinicId, IDbConnection conn);
    Task<IEnumerable<User>?> GetAvailableDoctorsAsync(Guid clinicId, IDbConnection conn);
    Task<bool> AssignAsync(Guid clinicId, Guid userId, IDbConnection conn);
    Task<bool> UnassignAsync(Guid clinicId, Guid userId, IDbConnection conn);
    Task<Clinic?> GetClinicByUserIdAsync(Guid userId, IDbConnection conn);
}
