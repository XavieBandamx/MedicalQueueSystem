using MedicalQueueSystem.Common;
using MedicalQueueSystem.DAL.Clinics;
using MedicalQueueSystem.DAL.Infrastructure;
namespace MedicalQueueSystem.BLL.Admin;
public sealed class AdminService : IAdminService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IClinicRepository _clinicRepository;

    public AdminService(IDbConnectionFactory connectionFactory, IClinicRepository clinicRepository)
    {
        _connectionFactory = connectionFactory;
        _clinicRepository = clinicRepository;
    }

    public async Task<AdminDashboardViewModel> GetDashboardDataAsync()
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            var clinics = await _clinicRepository.GetAllAsync(conn);

            return new AdminDashboardViewModel
            {
                TotalClinics = clinics.Count,
                Clinics = clinics,
                TotalDoctors = 0,
                TotalTicketsToday = 0
            };
        }
        catch (Exception ex)
        {
            throw new Exception(ex.ToString());
        }
    }
}