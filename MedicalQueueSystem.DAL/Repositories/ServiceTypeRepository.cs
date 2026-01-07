using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Repositories;

public sealed class ServiceTypeRepository : IServiceTypeRepository
{
    public async Task<ServiceType?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                name as "Name",
                is_active as "IsActive"
            from service_types
            order by name asc
            limit 1;
        """;

        return await conn.QueryFirstOrDefaultAsync<ServiceType>(sql, transaction: tx);
    }

    public async Task<Guid> InsertAsync(ServiceType serviceType, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            insert into service_types (id, name, is_active)
            values (@Id, @Name, @IsActive);
        """;

        serviceType.Id = serviceType.Id == Guid.Empty ? Guid.NewGuid() : serviceType.Id;

        await conn.ExecuteAsync(sql, new
        {
            serviceType.Id,
            serviceType.Name,
            serviceType.IsActive
        }, tx);

        return serviceType.Id;
    }
}
