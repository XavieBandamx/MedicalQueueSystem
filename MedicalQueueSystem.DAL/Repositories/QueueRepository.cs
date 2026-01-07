using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Repositories;

public sealed class QueueRepository : IQueueRepository
{
    public async Task<Queue?> GetByIdAsync(Guid queueId, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select 
                id as "Id",
                clinic_id as "ClinicId",
                service_type_id as "ServiceTypeId",
                name as "Name",
                prefix as "Prefix",
                current_number as "CurrentNumber",
                is_active as "IsActive"
            from queues
            where id = @QueueId;
        """;

        return await conn.QueryFirstOrDefaultAsync<Queue>(sql, new { QueueId = queueId }, tx);
    }

    public async Task<int> IncrementCurrentNumberAsync(Guid queueId, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            update queues
            set current_number = current_number + 1
            where id = @QueueId;
        """;

        return await conn.ExecuteAsync(sql, new { QueueId = queueId }, tx);
    }
    public async Task<Queue?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
        select
            id as "Id",
            clinic_id as "ClinicId",
            service_type_id as "ServiceTypeId",
            name as "Name",
            prefix as "Prefix",
            current_number as "CurrentNumber",
            is_active as "IsActive"
        from queues
        order by created_at asc
        limit 1;
    """;

        return await conn.QueryFirstOrDefaultAsync<Queue>(sql, transaction: tx);
    }

    public async Task<Guid> InsertAsync(Queue queue, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
        insert into queues (
            id, clinic_id, service_type_id, name,
            prefix, current_number, is_active, created_at
        )
        values (
            @Id, @ClinicId, @ServiceTypeId, @Name,
            @Prefix, @CurrentNumber, @IsActive, now()
        );
    """;

        queue.Id = queue.Id == Guid.Empty ? Guid.NewGuid() : queue.Id;

        await conn.ExecuteAsync(sql, new
        {
            queue.Id,
            queue.ClinicId,
            queue.ServiceTypeId,
            queue.Name,
            queue.Prefix,
            queue.CurrentNumber,
            queue.IsActive
        }, tx);

        return queue.Id;
    }
    public async Task<(string Prefix, int CurrentNumber)> IncrementAndGetAsync(Guid queueId, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
        update queues
        set current_number = current_number + 1
        where id = @QueueId
        returning prefix, current_number;
    """;

        var result = await conn.QueryFirstOrDefaultAsync<(string Prefix, int CurrentNumber)>(
            sql,
            new { QueueId = queueId },
            tx);

        if (string.IsNullOrWhiteSpace(result.Prefix))
            throw new InvalidOperationException("Queue not found or prefix missing.");

        return result;
    }


}
