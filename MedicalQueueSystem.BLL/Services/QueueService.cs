using MedicalQueueSystem.BLL.Abstractions;
using MedicalQueueSystem.BLL.Exceptions;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.DAL.Infrastructure;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.BLL.Services;

public sealed class QueueService : IQueueService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ITicketRepository _ticketRepository;
    private readonly ITicketAssignmentRepository _assignmentRepository;

    public QueueService(
        IDbConnectionFactory connectionFactory,
        ITicketRepository ticketRepository,
        ITicketAssignmentRepository assignmentRepository)
    {
        _connectionFactory = connectionFactory;
        _ticketRepository = ticketRepository;
        _assignmentRepository = assignmentRepository;
    }

    public async Task AcceptTicketAsync(Guid ticketId, Guid doctorId)
    {
        await using var uow = new UnitOfWork(_connectionFactory);

        var updated = await _ticketRepository.AcceptTicketAsync(ticketId, uow.Connection, uow.Transaction);
        if (updated != 1)
            throw new BusinessException("Ticket is not available.");

        var exists = await _assignmentRepository.ExistsAsync(ticketId, doctorId, uow.Connection, uow.Transaction);
        if (!exists)
        {
            var assignment = new TicketAssignment
            {
                Id = Guid.NewGuid(),
                TicketId = ticketId,
                DoctorId = doctorId,
                JoinedAt = DateTime.UtcNow
            };

            await _assignmentRepository.InsertAsync(assignment, uow.Connection, uow.Transaction);
        }

        uow.Commit();
    }

    public async Task FinishTicketAsync(Guid ticketId)
    {
        await using var uow = new UnitOfWork(_connectionFactory);

        var updated = await _ticketRepository.FinishTicketAsync(ticketId, uow.Connection, uow.Transaction);
        if (updated != 1)
            throw new BusinessException("Ticket is not in progress.");

        uow.Commit();
    }
}
