using MedicalQueueSystem.Common.Clinics;

namespace MedicalQueueSystem.BLL.Clinics;

public interface IClinicUserService
{
    Task<ClinicDoctorManagementViewModel?> GetManagementAsync(Guid clinicId);
    Task<bool> AssignAsync(Guid clinicId, Guid userId);
    Task<bool> UnassignAsync(Guid clinicId, Guid userId);
}
