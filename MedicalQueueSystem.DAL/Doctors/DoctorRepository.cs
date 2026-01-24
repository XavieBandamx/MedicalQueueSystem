using Dapper;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.Entity.Models;
using System.Data;
namespace MedicalQueueSystem.DAL.Doctors;
public sealed class DoctorRepository : IDoctorRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DoctorRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IEnumerable<Doctor>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Doctors";
        return await connection.QueryAsync<Doctor>(sql);
    }
    public async Task<IEnumerable<Doctor>> GetByClinicIdAsync(Guid clinicId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
        SELECT 
            d.id, 
            d.name, 
            d.specialty, 
            d.is_active AS IsActive, 
            d.license_number AS LicenseNumber, 
            d.phone, 
            d.email, 
            d.biography, 
            d.picture_url AS PictureUrl, 
            d.joined_at AS JoinedAt
        FROM doctors d
        INNER JOIN clinic_doctors cd ON d.id = cd.doctor_id
        WHERE cd.clinic_id = @clinicId";

        return await connection.QueryAsync<Doctor>(sql, new { clinicId });
    }

    public async Task<Doctor?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
        SELECT 
            id, name, specialty, 
            is_active AS IsActive, 
            license_number AS LicenseNumber, 
            phone, email, biography, 
            picture_url AS PictureUrl, 
            joined_at AS JoinedAt 
        FROM doctors WHERE id = @id";

        return await connection.QueryFirstOrDefaultAsync<Doctor>(sql, new { id });
    }
    public async Task<Doctor?> GetByLicenseAsync(string licenseNumber)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
        SELECT 
            id, name, specialty, 
            is_active AS IsActive, 
            license_number AS LicenseNumber, 
            phone, email, biography, 
            picture_url AS PictureUrl, 
            joined_at AS JoinedAt 
        FROM doctors WHERE license_number = @licenseNumber";
        return await connection.QueryFirstOrDefaultAsync<Doctor>(sql, new { licenseNumber });
    }
    public async Task<bool> AssignToClinicAsync(Guid doctorId, Guid clinicId)
    {
        using var connection = _connectionFactory.CreateConnection();
        // Usamos ON CONFLICT para evitar errores si el doctor ya estaba asignado a esa clínica
        const string sql = @"
        INSERT INTO clinic_doctors (clinic_id, doctor_id) 
        VALUES (@clinicId, @doctorId)
        ON CONFLICT (clinic_id, doctor_id) DO NOTHING";

        var rows = await connection.ExecuteAsync(sql, new { clinicId, doctorId });
        return rows > 0;
    }

    public async Task<Guid> CreateAsync(Doctor doctor, Guid clinicId)
    {
        using var connection = _connectionFactory.CreateConnection();
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();
        try
        {
            const string sqlDoctor = @"
                INSERT INTO doctors (id, name, specialty, is_active, license_number, phone, email, biography, picture_url, joined_at)
                VALUES (@Id, @Name, @Specialty, @IsActive, @LicenseNumber, @Phone, @Email, @Biography, @PictureUrl, @JoinedAt)";

            await connection.ExecuteAsync(sqlDoctor, doctor, tx);

            const string sqlRelation = "INSERT INTO clinic_doctors (clinic_id, doctor_id) VALUES (@clinicId, @Id)";
            await connection.ExecuteAsync(sqlRelation, new { clinicId, doctor.Id }, tx);

            tx.Commit();
            return doctor.Id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Doctor doctor)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            UPDATE doctors SET 
                name = @Name, specialty = @Specialty, is_active = @IsActive, 
                license_number = @LicenseNumber, phone = @Phone, email = @Email, 
                biography = @Biography, picture_url = @PictureUrl
            WHERE id = @Id";

        var rows = await connection.ExecuteAsync(sql, doctor);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "DELETE FROM doctors WHERE id = @id";
        var rows = await connection.ExecuteAsync(sql, new { id });
        return rows > 0;
    }
    public async Task<bool> RemoveFromClinicAsync(Guid doctorId, Guid clinicId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "DELETE FROM clinic_doctors WHERE doctor_id = @doctorId AND clinic_id = @clinicId";
        var rows = await connection.ExecuteAsync(sql, new { doctorId, clinicId });
        return rows > 0;
    }

    public async Task<Doctor?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = "SELECT * FROM doctors LIMIT 1";
        return await conn.QueryFirstOrDefaultAsync<Doctor>(sql, transaction: tx);
    }

    public async Task<int> InsertAsync(Doctor doctor, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = @"
            INSERT INTO doctors (id, name, specialty, is_active, license_number, phone, email, biography, picture_url, joined_at)
            VALUES (@Id, @Name, @Specialty, @IsActive, @LicenseNumber, @Phone, @Email, @Biography, @PictureUrl, @JoinedAt)";

        return await conn.ExecuteAsync(sql, doctor, transaction: tx);
    }
}