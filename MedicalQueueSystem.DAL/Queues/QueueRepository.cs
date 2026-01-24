using System.Data;
using Dapper;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Queues;

public sealed class QueueRepository : IQueueRepository
{
    public async Task<Queue?> GetByIdAsync(Guid queueId, IDbConnection conn, IDbTransaction? tx = null)
    {
        try
        {
            const string sql = """
            select 
                id as "Id",
                clinic_id as "ClinicId",
                service_type_id as "ServiceTypeId",
                name as "Name",
                prefix as "Prefix",
                current_number as "CurrentNumber",
                is_active as "IsActive",
                created_at as "CreatedAt"
            from public.queues
            where id = @QueueId;
            """;

            return await conn.QueryFirstOrDefaultAsync<Queue>(sql, new { QueueId = queueId }, transaction: tx);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener la cola por id.", ex);
        }
    }

    public async Task<int> IncrementCurrentNumberAsync(Guid queueId, IDbConnection conn, IDbTransaction tx)
    {
        try
        {
            const string sql = """
            update public.queues
            set current_number = current_number + 1
            where id = @QueueId;
            """;

            return await conn.ExecuteAsync(sql, new { QueueId = queueId }, transaction: tx);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al incrementar el número actual de la cola.", ex);
        }
    }

    public async Task<Queue?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        try
        {
            const string sql = """
            select
                id as "Id",
                clinic_id as "ClinicId",
                service_type_id as "ServiceTypeId",
                name as "Name",
                prefix as "Prefix",
                current_number as "CurrentNumber",
                is_active as "IsActive",
                created_at as "CreatedAt"
            from public.queues
            order by created_at asc
            limit 1;
            """;

            return await conn.QueryFirstOrDefaultAsync<Queue>(sql, transaction: tx);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener la primera cola.", ex);
        }
    }

    public async Task<Queue?> GetFirstActiveByClinicIdAsync(Guid clinicId, IDbConnection conn, IDbTransaction? tx = null)
    {
        try
        {
            const string sql = """
            select
                id as "Id",
                clinic_id as "ClinicId",
                service_type_id as "ServiceTypeId",
                name as "Name",
                prefix as "Prefix",
                current_number as "CurrentNumber",
                is_active as "IsActive",
                created_at as "CreatedAt"
            from public.queues
            where clinic_id = @ClinicId
              and is_active = true
            order by created_at asc
            limit 1;
            """;

            return await conn.QueryFirstOrDefaultAsync<Queue>(sql, new { ClinicId = clinicId }, transaction: tx);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener la cola activa por clínica.", ex);
        }
    }

    public async Task<Guid> InsertAsync(Queue queue, IDbConnection conn, IDbTransaction tx)
    {
        try
        {
            const string sql = """
            insert into public.queues
            (
                id,
                clinic_id,
                service_type_id,
                name,
                prefix,
                current_number,
                is_active,
                created_at
            )
            values
            (
                @Id,
                @ClinicId,
                @ServiceTypeId,
                @Name,
                @Prefix,
                @CurrentNumber,
                @IsActive,
                now()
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
            }, transaction: tx);

            return queue.Id;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al insertar la cola.", ex);
        }
    }

    public async Task<(string Prefix, int CurrentNumber)> IncrementAndGetAsync(Guid queueId, IDbConnection conn, IDbTransaction tx)
    {
        try
        {
            const string sql = """
            update public.queues
            set current_number = current_number + 1
            where id = @QueueId
            returning prefix as "Prefix", current_number as "CurrentNumber";
            """;

            var result = await conn.QueryFirstOrDefaultAsync<(string Prefix, int CurrentNumber)>(
                sql,
                new { QueueId = queueId },
                transaction: tx);

            if (string.IsNullOrWhiteSpace(result.Prefix))
            {
                throw new InvalidOperationException("Queue not found or prefix missing.");
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al incrementar y obtener el estado de la cola.", ex);
        }
    }
}
