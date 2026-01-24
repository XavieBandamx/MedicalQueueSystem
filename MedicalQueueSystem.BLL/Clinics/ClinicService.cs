using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Queues;
using MedicalQueueSystem.DAL.ServiceTypes;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.BLL.Clinics;

public sealed class ClinicService : IClinicService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IClinicRepository _clinicRepository;
    private readonly IServiceTypeRepository _serviceTypeRepository;
    private readonly IQueueRepository _queueRepository;

    public ClinicService(
        IDbConnectionFactory connectionFactory,
        IClinicRepository clinicRepository,
        IServiceTypeRepository serviceTypeRepository,
        IQueueRepository queueRepository)
    {
        _connectionFactory = connectionFactory;
        _clinicRepository = clinicRepository;
        _serviceTypeRepository = serviceTypeRepository;
        _queueRepository = queueRepository;
    }

    public async Task<IEnumerable<Clinic>> GetAllClinicsAsync()
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            return await _clinicRepository.GetAllAsync(conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener clínicas.", ex);
        }
    }

    public async Task<Clinic?> GetClinicByIdAsync(Guid id)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            return await _clinicRepository.GetByIdAsync(id, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener clínica.", ex);
        }
    }

    public async Task CreateClinicAsync(Clinic clinic)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                if (clinic.Id == Guid.Empty)
                {
                    clinic.Id = Guid.NewGuid();
                }

                await _clinicRepository.InsertAsync(clinic, conn, tx);

                var general = await _serviceTypeRepository.GetByNameAsync("General", conn, tx);
                Guid serviceTypeId;

                if (general is null)
                {
                    var serviceType = new ServiceType
                    {
                        Id = Guid.NewGuid(),
                        Name = "General",
                        IsActive = true
                    };

                    serviceTypeId = await _serviceTypeRepository.InsertAsync(serviceType, conn, tx);
                }
                else
                {
                    serviceTypeId = general.Id;
                }

                var queue = new Queue
                {
                    Id = Guid.NewGuid(),
                    ClinicId = clinic.Id,
                    ServiceTypeId = serviceTypeId,
                    Name = "General",
                    Prefix = "A",
                    CurrentNumber = 0,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _queueRepository.InsertAsync(queue, conn, tx);

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al crear clínica.", ex);
        }
    }

    public async Task UpdateClinicAsync(Clinic clinic)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                await _clinicRepository.UpdateAsync(clinic, conn, tx);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar clínica.", ex);
        }
    }

    public async Task DeleteClinicAsync(Guid id)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                await _clinicRepository.DeleteAsync(id, conn, tx);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al eliminar clínica.", ex);
        }
    }
}
