using MedicalQueueSystem.Common.Home;

namespace MedicalQueueSystem.BLL.Home;

public interface IHomeService
{
    Task<DoctorHomeViewModel> GetDoctorHomeAsync(Guid userId);
}
