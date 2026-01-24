using MedicalQueueSystem.BLL.Admin;
using MedicalQueueSystem.BLL.Auth;
using MedicalQueueSystem.BLL.Clinics;
using MedicalQueueSystem.BLL.Doctors;
using MedicalQueueSystem.BLL.Home;
using MedicalQueueSystem.BLL.Queues;
using MedicalQueueSystem.BLL.Security;
using MedicalQueueSystem.BLL.Seed;
using MedicalQueueSystem.BLL.Tickets;
using MedicalQueueSystem.BLL.Users;
using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.DAL.Doctors;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Queues;
using MedicalQueueSystem.DAL.ServiceTypes;
using MedicalQueueSystem.DAL.Tickets;
using MedicalQueueSystem.DAL.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace MedicalQueueSystem.IOC;

public static class DependencyInjection
{
    public static IServiceCollection AddMedicalQueueSystem(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Postgres is missing.");

        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));

        services.AddScoped<IQueueRepository, QueueRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketAssignmentRepository, TicketAssignmentRepository>();

        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IQueueService, QueueService>();
        services.AddScoped<IQueueStateService, QueueStateService>();

        services.AddScoped<IClinicRepository, ClinicRepository>();
        services.AddScoped<IClinicService, ClinicService>();
        services.AddScoped<IServiceTypeRepository, ServiceTypeRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IDoctorQueueRepository, DoctorQueueRepository>();

        services.AddScoped<ISeedService, SeedService>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHashService, PasswordHashService>();
        services.AddScoped<IAdminService, AdminService>();

        services.AddScoped<IClinicUserRepository, ClinicUserRepository>();
        services.AddScoped<IClinicUserService, ClinicUserService>();
        services.AddScoped<IHomeService, HomeService>();
        services.AddScoped<IQueueLookupService, QueueLookupService>();

        return services;
    }
}
