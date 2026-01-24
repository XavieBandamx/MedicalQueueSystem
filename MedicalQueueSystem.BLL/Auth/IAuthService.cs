using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Auth;
public interface IAuthService
{
    Task<User?> AuthenticateAsync(string username, string password);
}