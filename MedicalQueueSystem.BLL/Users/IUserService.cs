using MedicalQueueSystem.Common.Users;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Users;
public interface IUserService
{
    Task<IEnumerable<User>?> GetAllAsync();
    Task<int> GetTotalCountAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> CreateAsync(CreateUserRequestDto model);
    Task<User?> UpdateAsync(UpdateUserRequestDto model);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> DisableAsync(Guid id);
}
