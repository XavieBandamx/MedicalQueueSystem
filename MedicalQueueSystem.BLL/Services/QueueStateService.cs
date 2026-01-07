using MedicalQueueSystem.BLL.Abstractions;
using MedicalQueueSystem.Common.DTOs;
using MedicalQueueSystem.DAL.Abstractions;

namespace MedicalQueueSystem.BLL.Services;

public sealed class QueueStateService : IQueueStateService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ITicketRepository _ticketRepository;

    public QueueStateService(IDbConnectionFactory connectionFactory, ITicketRepository ticketRepository)
    {
        _connectionFactory = connectionFactory;
        _ticketRepository = ticketRepository;
    }

    public async Task<QueueStateDto> GetQueueStateAsync(Guid queueId)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        var current = await _ticketRepository.GetCurrentTicketAsync(queueId, conn);
        var waiting = await _ticketRepository.GetWaitingTicketsAsync(queueId, take: 6, conn);

        return new QueueStateDto
        {
            QueueId = queueId,
            CurrentTicketId = current?.Id,
            CurrentTicket = current?.TicketNumber,
            NextTickets = waiting.Select(x => x.TicketNumber).ToList()
        };
    }
}
