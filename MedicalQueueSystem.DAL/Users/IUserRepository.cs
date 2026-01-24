using MedicalQueueSystem.Entity.Models;
using System.Data;
namespace MedicalQueueSystem.DAL.Users;
public interface IUserRepository
{
    Task<IEnumerable<User>?> GetAllAsync(IDbConnection conn);
    Task<User?> GetByIdAsync(Guid id, IDbConnection conn);
    Task<User?> GetByUsernameAsync(string username, IDbConnection conn);
    Task<User?> CreateAsync(User user, IDbConnection conn);
    Task<User?> UpdateAsync(User user, IDbConnection conn);
    Task<bool> DeleteAsync(Guid id, IDbConnection conn);
    Task<bool> DisableAsync(Guid id, IDbConnection conn);
}
