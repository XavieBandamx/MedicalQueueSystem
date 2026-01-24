using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.DAL.Doctors;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Queues;
using MedicalQueueSystem.DAL.ServiceTypes;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Seed;
public sealed class SeedService : ISeedService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IClinicRepository _clinicRepository;
    private readonly IServiceTypeRepository _serviceTypeRepository;
    private readonly IQueueRepository _queueRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IDoctorQueueRepository _doctorQueueRepository;

    public SeedService(
        IDbConnectionFactory connectionFactory,
        IClinicRepository clinicRepository,
        IServiceTypeRepository serviceTypeRepository,
        IQueueRepository queueRepository,
        IDoctorRepository doctorRepository,
        IDoctorQueueRepository doctorQueueRepository)
    {
        _connectionFactory = connectionFactory;
        _clinicRepository = clinicRepository;
        _serviceTypeRepository = serviceTypeRepository;
        _queueRepository = queueRepository;
        _doctorRepository = doctorRepository;
        _doctorQueueRepository = doctorQueueRepository;
    }

    public async Task SeedAsync()
    {
        await using var uow = new UnitOfWork(_connectionFactory);

        var clinic = await _clinicRepository.GetFirstAsync(uow.Connection, uow.Transaction);
        if (clinic is null)
        {
            clinic = new Clinic { Name = "Default Clinic", IsActive = true };
            await _clinicRepository.InsertAsync(clinic, uow.Connection, uow.Transaction);
        }

        var serviceType = await _serviceTypeRepository.GetFirstAsync(uow.Connection, uow.Transaction);
        if (serviceType is null)
        {
            serviceType = new ServiceType { Name = "Consulta General", IsActive = true };
            await _serviceTypeRepository.InsertAsync(serviceType, uow.Connection, uow.Transaction);
        }

        var queue = await _queueRepository.GetFirstAsync(uow.Connection, uow.Transaction);
        if (queue is null)
        {
            queue = new Queue
            {
                ClinicId = clinic.Id,
                ServiceTypeId = serviceType.Id,
                Name = "Consulta General - Default",
                Prefix = "A",
                CurrentNumber = 0,
                IsActive = true
            };

            await _queueRepository.InsertAsync(queue, uow.Connection, uow.Transaction);
        }

        var existingDoctor = await _doctorRepository.GetFirstAsync(uow.Connection, uow.Transaction);
        if (existingDoctor is null)
        {
            var doctor1 = new Doctor { Name = "Dr. Demo 1", Specialty = "General", IsActive = true };
            var doctor2 = new Doctor { Name = "Dr. Demo 2", Specialty = "General", IsActive = true };

            await _doctorRepository.InsertAsync(doctor1, uow.Connection, uow.Transaction);
            await _doctorRepository.InsertAsync(doctor2, uow.Connection, uow.Transaction);

            await _doctorQueueRepository.InsertAsync(doctor1.Id, queue.Id, uow.Connection, uow.Transaction);
            await _doctorQueueRepository.InsertAsync(doctor2.Id, queue.Id, uow.Connection, uow.Transaction);
        }

        uow.Commit();
    }
}