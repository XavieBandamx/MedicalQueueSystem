using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.DAL.Queues;

namespace MedicalQueueSystem.BLL.Queues;

public sealed class QueueLookupService : IQueueLookupService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IQueueRepository _queueRepository;

    public QueueLookupService(
        IDbConnectionFactory connectionFactory,
        IQueueRepository queueRepository)
    {
        _connectionFactory = connectionFactory;
        _queueRepository = queueRepository;
    }

    public async Task<Guid?> GetDefaultQueueIdByClinicIdAsync(Guid clinicId)
    {
        try
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            var queue = await _queueRepository.GetFirstActiveByClinicIdAsync(clinicId, conn);
            return queue?.Id;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener la cola por clínica.", ex);
        }
    }
}
