using System.Data;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.DAL.Clinics;
public interface IClinicRepository
{
    Task<Clinic?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<IReadOnlyList<Clinic>> GetAllAsync(IDbConnection conn);
    Task<Clinic?> GetByIdAsync(Guid id, IDbConnection conn);
    Task<Guid> InsertAsync(Clinic clinic, IDbConnection conn, IDbTransaction tx);
    Task UpdateAsync(Clinic clinic, IDbConnection conn, IDbTransaction tx);
    Task DeleteAsync(Guid id, IDbConnection conn, IDbTransaction tx);
}