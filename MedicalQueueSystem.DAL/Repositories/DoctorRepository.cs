using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Repositories;

public sealed class DoctorRepository : IDoctorRepository
{
    public async Task<Doctor?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                name as "Name",
                specialty as "Specialty",
                is_active as "IsActive"
            from doctors
            order by name asc
            limit 1;
        """;

        return await conn.QueryFirstOrDefaultAsync<Doctor>(sql, transaction: tx);
    }

    public async Task<Guid> InsertAsync(Doctor doctor, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            insert into doctors (id, name, specialty, is_active)
            values (@Id, @Name, @Specialty, @IsActive);
        """;

        doctor.Id = doctor.Id == Guid.Empty ? Guid.NewGuid() : doctor.Id;

        await conn.ExecuteAsync(sql, new
        {
            doctor.Id,
            doctor.Name,
            doctor.Specialty,
            doctor.IsActive
        }, tx);

        return doctor.Id;
    }
}
