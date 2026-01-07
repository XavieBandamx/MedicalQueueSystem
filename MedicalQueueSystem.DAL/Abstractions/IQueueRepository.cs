using System.Data;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface IQueueRepository
{
    Task<Queue?> GetByIdAsync(Guid queueId, IDbConnection conn, IDbTransaction? tx = null);
    Task<int> IncrementCurrentNumberAsync(Guid queueId, IDbConnection conn, IDbTransaction tx);
    Task<Queue?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<Guid> InsertAsync(Queue queue, IDbConnection conn, IDbTransaction tx);
    Task<(string Prefix, int CurrentNumber)> IncrementAndGetAsync(Guid queueId, IDbConnection conn, IDbTransaction tx);

}
