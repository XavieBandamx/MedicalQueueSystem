using System.Data;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface IServiceTypeRepository
{
    Task<ServiceType?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<Guid> InsertAsync(ServiceType serviceType, IDbConnection conn, IDbTransaction tx);
}
