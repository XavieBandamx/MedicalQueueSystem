using System.Data;
namespace MedicalQueueSystem.DAL.Queues;
public interface IDoctorQueueRepository
{
    Task<int> InsertAsync(Guid doctorId, Guid queueId, IDbConnection conn, IDbTransaction tx);
}
