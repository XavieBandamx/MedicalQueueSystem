using MedicalQueueSystem.Common.Clinics;
using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Users;

namespace MedicalQueueSystem.BLL.Clinics;

public sealed class ClinicUserService : IClinicUserService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IClinicRepository _clinicRepository;
    private readonly IClinicUserRepository _clinicUserRepository;
    private readonly IUserRepository _userRepository;

    public ClinicUserService(
        IDbConnectionFactory connectionFactory,
        IClinicRepository clinicRepository,
        IClinicUserRepository clinicUserRepository,
        IUserRepository userRepository)
    {
        _connectionFactory = connectionFactory;
        _clinicRepository = clinicRepository;
        _clinicUserRepository = clinicUserRepository;
        _userRepository = userRepository;
    }

    public async Task<ClinicDoctorManagementViewModel?> GetManagementAsync(Guid clinicId)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            var clinic = await _clinicRepository.GetByIdAsync(clinicId, conn);
            if (clinic is null)
            {
                return null;
            }

            var assigned = await _clinicUserRepository.GetAssignedDoctorsAsync(clinicId, conn);
            var available = await _clinicUserRepository.GetAvailableDoctorsAsync(clinicId, conn);

            return new ClinicDoctorManagementViewModel
            {
                Clinic = clinic,
                AssignedDoctors = assigned,
                AvailableDoctors = available
            };
        }
        catch (Exception ex)
        {
            throw new Exception("Error al cargar gestión de doctores por clínica.", ex);
        }
    }

    public async Task<bool> AssignAsync(Guid clinicId, Guid userId)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            var clinic = await _clinicRepository.GetByIdAsync(clinicId, conn);
            if (clinic is null)
            {
                return false;
            }

            var user = await _userRepository.GetByIdAsync(userId, conn);
            if (user is null || user.Role != "Doctor" || user.IsActive == false)
            {
                return false;
            }

            return await _clinicUserRepository.AssignAsync(clinicId, userId, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al asignar doctor.", ex);
        }
    }

    public async Task<bool> UnassignAsync(Guid clinicId, Guid userId)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            return await _clinicUserRepository.UnassignAsync(clinicId, userId, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al desasignar doctor.", ex);
        }
    }
}
