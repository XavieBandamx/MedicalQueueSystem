using MedicalQueueSystem.Common.DTOs;

namespace MedicalQueueSystem.BLL.Abstractions;

public interface IQueueStateService
{
    Task<QueueStateDto> GetQueueStateAsync(Guid queueId);
}
