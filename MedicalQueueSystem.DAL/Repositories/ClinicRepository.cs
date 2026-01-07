using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Repositories;

public sealed class ClinicRepository : IClinicRepository
{
    public async Task<Clinic?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                name as "Name",
                is_active as "IsActive"
            from clinics
            order by name asc
            limit 1;
        """;

        return await conn.QueryFirstOrDefaultAsync<Clinic>(sql, transaction: tx);
    }

    public async Task<Guid> InsertAsync(Clinic clinic, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            insert into clinics (id, name, is_active)
            values (@Id, @Name, @IsActive);
        """;

        clinic.Id = clinic.Id == Guid.Empty ? Guid.NewGuid() : clinic.Id;

        await conn.ExecuteAsync(sql, new
        {
            clinic.Id,
            clinic.Name,
            clinic.IsActive
        }, tx);

        return clinic.Id;
    }
}
