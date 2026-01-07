using System.Data;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface IDoctorQueueRepository
{
    Task<int> InsertAsync(Guid doctorId, Guid queueId, IDbConnection conn, IDbTransaction tx);
}
