using MedicalQueueSystem.Common;
namespace MedicalQueueSystem.BLL.Admin;
public interface IAdminService
{
    Task<AdminDashboardViewModel> GetDashboardDataAsync();
}