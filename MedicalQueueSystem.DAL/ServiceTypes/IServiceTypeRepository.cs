using System.Data;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.DAL.ServiceTypes;
public interface IServiceTypeRepository
{
    Task<ServiceType?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<ServiceType?> GetByNameAsync(string name, IDbConnection conn, IDbTransaction? tx = null);
    Task<Guid> InsertAsync(ServiceType serviceType, IDbConnection conn, IDbTransaction tx);
}
