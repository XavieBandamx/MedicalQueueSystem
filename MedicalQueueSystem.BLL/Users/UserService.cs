using MedicalQueueSystem.BLL.Security;
using MedicalQueueSystem.Common.Users;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Users;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.BLL.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IPasswordHashService _passwordHashService;

    public UserService(
        IUserRepository userRepository,
        IDbConnectionFactory connectionFactory,
        IPasswordHashService passwordHashService)
    {
        _userRepository = userRepository;
        _connectionFactory = connectionFactory;
        _passwordHashService = passwordHashService;
    }

    public async Task<IEnumerable<User>?> GetAllAsync()
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            return await _userRepository.GetAllAsync(conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener usuarios.", ex);
        }
    }

    public async Task<int> GetTotalCountAsync()
    {
        try
        {
            var users = await GetAllAsync();
            return users?.Count() ?? 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al contar usuarios.", ex);
        }
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                throw new Exception("Id inválido.");
            }

            using var conn = _connectionFactory.CreateConnection();
            return await _userRepository.GetByIdAsync(id, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener usuario.", ex);
        }
    }

    public async Task<User?> CreateAsync(CreateUserRequestDto model)
    {
        try
        {
            if (model is null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (string.IsNullOrWhiteSpace(model.Username))
            {
                throw new Exception("Username es requerido.");
            }

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                throw new Exception("La contraseña es requerida.");
            }

            using var conn = _connectionFactory.CreateConnection();

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = model.Username.Trim(),
                Name = model.Name.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                PasswordHash = _passwordHashService.HashPassword(model.Password),
                Role = model.Role.Trim(),
                IsActive = true,
                PictureUrl = model.PictureUrl
            };

            return await _userRepository.CreateAsync(user, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al crear usuario.", ex);
        }
    }

    public async Task<User?> UpdateAsync(UpdateUserRequestDto model)
    {
        try
        {
            if (model is null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (model.Id == Guid.Empty)
            {
                throw new Exception("Id inválido.");
            }

            using var conn = _connectionFactory.CreateConnection();

            var current = await _userRepository.GetByIdAsync(model.Id, conn);
            if (current is null)
            {
                throw new Exception("Usuario no encontrado.");
            }

            var user = new User
            {
                Id = model.Id,
                Username = model.Username.Trim(),
                Name = model.Name.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                PasswordHash = current.PasswordHash,
                Role = model.Role.Trim(),
                IsActive = model.IsActive,
                PictureUrl = model.PictureUrl
            };

            return await _userRepository.UpdateAsync(user, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar usuario.", ex);
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                throw new Exception("Id inválido.");
            }

            using var conn = _connectionFactory.CreateConnection();
            return await _userRepository.DeleteAsync(id, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al eliminar usuario.", ex);
        }
    }

    public async Task<bool> DisableAsync(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                throw new Exception("Id inválido.");
            }

            using var conn = _connectionFactory.CreateConnection();
            return await _userRepository.DisableAsync(id, conn);
        }
        catch (Exception ex)
        {
            throw new Exception("Error al deshabilitar usuario.", ex);
        }
    }
}
