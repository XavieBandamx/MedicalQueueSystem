using Dapper;
using MedicalQueueSystem.Entity.Models;
using System.Data;

namespace MedicalQueueSystem.DAL.Clinics;

public sealed class ClinicUserRepository : IClinicUserRepository
{
    public async Task<IEnumerable<User>?> GetAssignedDoctorsAsync(Guid clinicId, IDbConnection conn)
    {
        try
        {
            const string sql = """
            select
                u.id as "Id",
                u.username as "Username",
                u.name as "Name",
                u.last_name as "LastName",
                u.email as "Email",
                u.password_hash as "PasswordHash",
                u.role as "Role",
                u.picture_url as "PictureUrl",
                u.is_active as "IsActive",
                u.created_at as "CreatedAt"
            from clinic_users cu
            inner join users u on u.id = cu.user_id
            where cu.clinic_id = @ClinicId
              and cu.is_active = true
              and u.role = 'Doctor'
            order by u.name, u.last_name;
            """;

            return await conn.QueryAsync<User>(sql, new { ClinicId = clinicId });
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener doctores asignados.", ex);
        }
    }

    public async Task<IEnumerable<User>?> GetAvailableDoctorsAsync(Guid clinicId, IDbConnection conn)
    {
        try
        {
            const string sql = """
            select
                u.id as "Id",
                u.username as "Username",
                u.name as "Name",
                u.last_name as "LastName",
                u.email as "Email",
                u.password_hash as "PasswordHash",
                u.role as "Role",
                u.picture_url as "PictureUrl",
                u.is_active as "IsActive",
                u.created_at as "CreatedAt"
            from users u
            where u.role = 'Doctor'
              and u.is_active = true
              and not exists
              (
                  select 1
                  from clinic_users cu
                  where cu.clinic_id = @ClinicId
                    and cu.user_id = u.id
                    and cu.is_active = true
              )
            order by u.name, u.last_name;
            """;

            return await conn.QueryAsync<User>(sql, new { ClinicId = clinicId });
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener doctores disponibles.", ex);
        }
    }

    public async Task<bool> AssignAsync(Guid clinicId, Guid userId, IDbConnection conn)
    {
        try
        {
            const string sql = """
            insert into clinic_users (clinic_id, user_id, is_active)
            values (@ClinicId, @UserId, true)
            on conflict (clinic_id, user_id)
            do update set is_active = true, assigned_at = current_timestamp;
            """;

            var affected = await conn.ExecuteAsync(sql, new { ClinicId = clinicId, UserId = userId });
            return affected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al asignar doctor a la clínica.", ex);
        }
    }

    public async Task<bool> UnassignAsync(Guid clinicId, Guid userId, IDbConnection conn)
    {
        try
        {
            const string sql = """
            update clinic_users
            set is_active = false
            where clinic_id = @ClinicId
              and user_id = @UserId;
            """;

            var affected = await conn.ExecuteAsync(sql, new { ClinicId = clinicId, UserId = userId });
            return affected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al desasignar doctor de la clínica.", ex);
        }
    }
    public async Task<Clinic?> GetClinicByUserIdAsync(Guid userId, IDbConnection conn)
    {
        try
        {
            const string sql = """
        select
            c.id as "Id",
            c.name as "Name",
            c.is_active as "IsActive",
            c.location as "Location",
            c.logo_url as "LogoUrl",
            c.description as "Description",
            c.phone as "Phone"
        from public.clinic_users cu
        inner join public.clinics c on c.id = cu.clinic_id
        where cu.user_id = @UserId
        order by cu.assigned_at desc
        limit 1;
        """;

            return await conn.QueryFirstOrDefaultAsync<Clinic>(sql, new { UserId = userId });
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener clínica asignada al usuario.", ex);
        }
    }


}
