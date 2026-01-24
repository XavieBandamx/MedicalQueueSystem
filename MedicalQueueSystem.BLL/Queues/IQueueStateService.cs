using MedicalQueueSystem.Common.DTOs;
namespace MedicalQueueSystem.BLL.Queues;
public interface IQueueStateService
{
    Task<QueueStateDto> GetQueueStateAsync(Guid queueId);
}
