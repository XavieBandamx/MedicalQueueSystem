using System.Data;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface IDoctorRepository
{
    Task<Doctor?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<Guid> InsertAsync(Doctor doctor, IDbConnection conn, IDbTransaction tx);
}
