using MedicalQueueSystem.BLL.Security;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Users;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Auth;
public sealed class AuthService : IAuthService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;

    public AuthService(
        IDbConnectionFactory connectionFactory,
        IUserRepository userRepository,
        IPasswordHashService passwordHashService)
    {
        _connectionFactory = connectionFactory;
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            using var conn = _connectionFactory.CreateConnection();

            var user = await _userRepository.GetByUsernameAsync(username.Trim(), conn);
            if (user is null)
            {
                return null;
            }

            if (user.IsActive == false)
            {
                return null;
            }

            var valid = _passwordHashService.VerifyPassword(password, user.PasswordHash);
            return valid ? user : null;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al autenticar usuario.", ex);
        }
    }
}
