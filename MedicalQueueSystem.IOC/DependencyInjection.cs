using MedicalQueueSystem.BLL.Abstractions;
using MedicalQueueSystem.BLL.Services;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Repositories;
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
        services.AddScoped<IServiceTypeRepository, ServiceTypeRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IDoctorQueueRepository, DoctorQueueRepository>();

        services.AddScoped<ISeedService, SeedService>();

        return services;
    }
}
