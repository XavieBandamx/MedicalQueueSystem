using Dapper;
using MedicalQueueSystem.Entity.Models;
using System.Data;

namespace MedicalQueueSystem.DAL.Users;

public class UserRepository : IUserRepository
{
    public async Task<IEnumerable<User>?> GetAllAsync(IDbConnection conn)
    {
        try
        {
            const string sql = """
            select
                id as "Id",
                username as "Username",
                name as "Name",
                last_name as "LastName",
                email as "Email",
                password_hash as "PasswordHash",
                role as "Role",
                picture_url as "PictureUrl",
                is_active as "IsActive",
                created_at as "CreatedAt"
            from users
            order by name, last_name;
            """;

            return await conn.QueryAsync<User>(sql);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener usuarios.", ex);
        }
    }

    public async Task<User?> GetByIdAsync(Guid id, IDbConnection conn)
    {
        try
        {
            const string sql = """
            select
                id as "Id",
                username as "Username",
                name as "Name",
                last_name as "LastName",
                email as "Email",
                password_hash as "PasswordHash",
                role as "Role",
                picture_url as "PictureUrl",
                is_active as "IsActive",
                created_at as "CreatedAt"
            from users
            where id = @Id;
            """;

            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener usuario por id.", ex);
        }
    }

    public async Task<User?> GetByUsernameAsync(string username, IDbConnection conn)
    {
        try
        {
            const string sql = """
            select
                id as "Id",
                username as "Username",
                name as "Name",
                last_name as "LastName",
                email as "Email",
                password_hash as "PasswordHash",
                role as "Role",
                picture_url as "PictureUrl",
                is_active as "IsActive",
                created_at as "CreatedAt"
            from users
            where username = @Username;
            """;

            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener usuario por username.", ex);
        }
    }

    public async Task<User?> CreateAsync(User user, IDbConnection conn)
    {
        try
        {
            const string sql = """
            insert into users
            (
                id,
                username,
                name,
                last_name,
                email,
                password_hash,
                role,
                picture_url,
                is_active
            )
            values
            (
                @Id,
                @Username,
                @Name,
                @LastName,
                @Email,
                @PasswordHash,
                @Role,
                @PictureUrl,
                @IsActive
            )
            returning
                id as "Id",
                username as "Username",
                name as "Name",
                last_name as "LastName",
                email as "Email",
                password_hash as "PasswordHash",
                role as "Role",
                picture_url as "PictureUrl",
                is_active as "IsActive",
                created_at as "CreatedAt";
            """;

            return await conn.QueryFirstOrDefaultAsync<User>(sql, user);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al crear usuario.", ex);
        }
    }

    public async Task<User?> UpdateAsync(User user, IDbConnection conn)
    {
        try
        {
            const string sql = """
            update users
            set
                username = @Username,
                name = @Name,
                last_name = @LastName,
                email = @Email,
                role = @Role,
                picture_url = @PictureUrl,
                is_active = @IsActive
            where id = @Id
            returning
                id as "Id",
                username as "Username",
                name as "Name",
                last_name as "LastName",
                email as "Email",
                password_hash as "PasswordHash",
                role as "Role",
                picture_url as "PictureUrl",
                is_active as "IsActive",
                created_at as "CreatedAt";
            """;

            return await conn.QueryFirstOrDefaultAsync<User>(sql, user);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar usuario.", ex);
        }
    }

    public async Task<bool> DeleteAsync(Guid id, IDbConnection conn)
    {
        try
        {
            const string sql = "delete from users where id = @Id;";
            var affected = await conn.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al eliminar usuario.", ex);
        }
    }

    public async Task<bool> DisableAsync(Guid id, IDbConnection conn)
    {
        try
        {
            const string sql = """
            update users
            set is_active = false
            where id = @Id;
            """;

            var affected = await conn.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al deshabilitar usuario.", ex);
        }
    }
}
