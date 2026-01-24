using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.DAL.Clinics;
public sealed class ClinicRepository : IClinicRepository
{
    private const string SelectFields = @"id as ""Id"", name as ""Name"", location as ""Location"", 
                                         logo_url as ""LogoUrl"", description as ""Description"", 
                                         phone as ""Phone"", is_active as ""IsActive""";

    public async Task<Clinic?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        try
        {
            string sql = $@"SELECT {SelectFields} FROM clinics ORDER BY name ASC LIMIT 1";
            return await conn.QueryFirstOrDefaultAsync<Clinic>(sql, transaction: tx);
        }
        catch (Exception ex) { throw new Exception(ex.ToString()); }
    }

    public async Task<IReadOnlyList<Clinic>> GetAllAsync(IDbConnection conn)
    {
        try
        {
            string sql = $@"SELECT {SelectFields} FROM clinics ORDER BY name ASC";
            var result = await conn.QueryAsync<Clinic>(sql);
            return result.ToList().AsReadOnly();
        }
        catch (Exception ex) { throw new Exception(ex.ToString()); }
    }

    public async Task<Clinic?> GetByIdAsync(Guid id, IDbConnection conn)
    {
        try
        {
            string sql = $@"SELECT {SelectFields} FROM clinics WHERE id = @id";
            return await conn.QueryFirstOrDefaultAsync<Clinic>(sql, new { id });
        }
        catch (Exception ex) { throw new Exception(ex.ToString()); }
    }

    public async Task<Guid> InsertAsync(Clinic clinic, IDbConnection conn, IDbTransaction tx)
    {
        try
        {
            const string sql = """
                INSERT INTO clinics (id, name, location, logo_url, description, phone, is_active)
                VALUES (@Id, @Name, @Location, @LogoUrl, @Description, @Phone, @IsActive);
            """;
            clinic.Id = clinic.Id == Guid.Empty ? Guid.NewGuid() : clinic.Id;
            await conn.ExecuteAsync(sql, clinic, tx);
            return clinic.Id;
        }
        catch (Exception ex) { throw new Exception(ex.ToString()); }
    }

    public async Task UpdateAsync(Clinic clinic, IDbConnection conn, IDbTransaction tx)
    {
        try
        {
            const string sql = @"UPDATE clinics SET 
                                name = @Name, 
                                location = @Location, 
                                logo_url = @LogoUrl, 
                                description = @Description, 
                                phone = @Phone, 
                                is_active = @IsActive 
                                WHERE id = @Id";
            await conn.ExecuteAsync(sql, clinic, tx);
        }
        catch (Exception ex) { throw new Exception(ex.ToString()); }
    }

    public async Task DeleteAsync(Guid id, IDbConnection conn, IDbTransaction tx)
    {
        try
        {
            const string sql = @"DELETE FROM clinics WHERE id = @id";
            await conn.ExecuteAsync(sql, new { id }, tx);
        }
        catch (Exception ex) { throw new Exception(ex.ToString()); }
    }
}