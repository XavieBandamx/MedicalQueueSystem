using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Abstractions;

namespace MedicalQueueSystem.DAL.Repositories;

public sealed class DoctorQueueRepository : IDoctorQueueRepository
{
    public async Task<int> InsertAsync(Guid doctorId, Guid queueId, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            insert into doctor_queues (doctor_id, queue_id)
            values (@DoctorId, @QueueId)
            on conflict (doctor_id, queue_id) do nothing;
        """;

        return await conn.ExecuteAsync(sql, new
        {
            DoctorId = doctorId,
            QueueId = queueId
        }, tx);
    }
}
