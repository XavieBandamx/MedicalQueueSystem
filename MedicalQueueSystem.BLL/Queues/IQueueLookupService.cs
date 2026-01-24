namespace MedicalQueueSystem.BLL.Queues;

public interface IQueueLookupService
{
    Task<Guid?> GetDefaultQueueIdByClinicIdAsync(Guid clinicId);
}
