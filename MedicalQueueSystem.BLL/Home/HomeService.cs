using MedicalQueueSystem.BLL.Queues;
using MedicalQueueSystem.Common.Home;
using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.DAL.Infrastructure;

namespace MedicalQueueSystem.BLL.Home;

public sealed class HomeService : IHomeService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IClinicUserRepository _clinicUserRepository;
    private readonly IQueueLookupService _queueLookupService;

    public HomeService(
        IDbConnectionFactory connectionFactory,
        IClinicUserRepository clinicUserRepository,
        IQueueLookupService queueLookupService)
    {
        _connectionFactory = connectionFactory;
        _clinicUserRepository = clinicUserRepository;
        _queueLookupService = queueLookupService;
    }

    public async Task<DoctorHomeViewModel> GetDoctorHomeAsync(Guid userId)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            var clinic = await _clinicUserRepository.GetClinicByUserIdAsync(userId, conn);

            Guid? queueId = null;
            if (clinic is not null)
            {
                queueId = await _queueLookupService.GetDefaultQueueIdByClinicIdAsync(clinic.Id);
            }

            return new DoctorHomeViewModel
            {
                Clinic = clinic,
                QueueId = queueId,
                DoctorId = userId
            };
        }
        catch (Exception ex)
        {
            throw new Exception("Error al cargar el panel del doctor.", ex);
        }
    }
}
