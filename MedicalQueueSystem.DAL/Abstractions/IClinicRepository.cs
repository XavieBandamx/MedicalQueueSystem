using System.Data;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface IClinicRepository
{
    Task<Clinic?> GetFirstAsync(IDbConnection conn, IDbTransaction? tx = null);
    Task<Guid> InsertAsync(Clinic clinic, IDbConnection conn, IDbTransaction tx);
}
