using MedicalQueueSystem.BLL.Exceptions;
using MedicalQueueSystem.DAL.Queues;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.Entity.Enums;
using MedicalQueueSystem.Entity.Models;
using MedicalQueueSystem.DAL.Tickets;
namespace MedicalQueueSystem.BLL.Tickets;
public sealed class TicketService : ITicketService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IQueueRepository _queueRepository;
    private readonly ITicketRepository _ticketRepository;

    public TicketService(
        IDbConnectionFactory connectionFactory,
        IQueueRepository queueRepository,
        ITicketRepository ticketRepository)
    {
        _connectionFactory = connectionFactory;
        _queueRepository = queueRepository;
        _ticketRepository = ticketRepository;
    }

    public async Task<Ticket> CreateTicketAsync(Guid queueId, string? patientName, string? notes)
    {
        await using var uow = new UnitOfWork(_connectionFactory);

        var queue = await _queueRepository.GetByIdAsync(queueId, uow.Connection, uow.Transaction);
        if (queue is null || queue.IsActive == false)
            throw new BusinessException("Queue not found or inactive.");

        var (prefix, currentNumber) = await _queueRepository.IncrementAndGetAsync(queueId, uow.Connection, uow.Transaction);

        var ticketNumber = $"{prefix}-{currentNumber:D3}";

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            QueueId = queueId,
            TicketNumber = ticketNumber,
            Status = TicketStatus.Waiting,
            Priority = 0,
            PatientName = string.IsNullOrWhiteSpace(patientName) ? null : patientName.Trim(),
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _ticketRepository.InsertAsync(ticket, uow.Connection, uow.Transaction);

        uow.Commit();
        return ticket;
    }
    public async Task<IReadOnlyList<Ticket>> GetWaitingTicketsAsync(Guid queueId, int take)
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        return await _ticketRepository.GetWaitingTicketsAsync(queueId, take, conn);
    }
    public async Task<int> GetTodayCountAsync()
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();
        var tickets = await _ticketRepository.GetAllAsync(conn);
        return tickets.Count(t => t.CreatedAt.Date == DateTime.UtcNow.Date);
    }
}
