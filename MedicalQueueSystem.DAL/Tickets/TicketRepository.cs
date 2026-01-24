using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Tickets;
using MedicalQueueSystem.Entity.Enums;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.DAL.Tickets;
public sealed class TicketRepository : ITicketRepository
{
    public async Task<IEnumerable<Ticket>> GetAllAsync(IDbConnection connection, IDbTransaction? transaction = null)
    {
        const string sql = "SELECT * FROM Tickets";
        return await connection.QueryAsync<Ticket>(sql, transaction: transaction);
    }
    public async Task<Guid> InsertAsync(Ticket ticket, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            insert into tickets (
                id, queue_id, ticket_number, status, priority,
                patient_name, notes,
                created_at, started_at, ended_at
            )
            values (
                @Id, @QueueId, @TicketNumber, @Status, @Priority,
                @PatientName, @Notes,
                @CreatedAt, @StartedAt, @EndedAt
            );
        """;

        ticket.Id = ticket.Id == Guid.Empty ? Guid.NewGuid() : ticket.Id;

        await conn.ExecuteAsync(sql, new
        {
            ticket.Id,
            ticket.QueueId,
            ticket.TicketNumber,
            Status = (int)ticket.Status,
            ticket.Priority,
            ticket.PatientName,
            ticket.Notes,
            ticket.CreatedAt,
            ticket.StartedAt,
            ticket.EndedAt
        }, tx);

        return ticket.Id;
    }

    public async Task<Ticket?> GetByIdAsync(Guid ticketId, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                queue_id as "QueueId",
                ticket_number as "TicketNumber",
                status as "Status",
                priority as "Priority",
                patient_name as "PatientName",
                notes as "Notes",
                created_at as "CreatedAt",
                started_at as "StartedAt",
                ended_at as "EndedAt"
            from tickets
            where id = @TicketId;
        """;

        var ticket = await conn.QueryFirstOrDefaultAsync<Ticket>(sql, new { TicketId = ticketId }, tx);
        if (ticket is null) return null;

        ticket.Status = (TicketStatus)Convert.ToInt32(ticket.Status);
        return ticket;
    }

    public async Task<IReadOnlyList<Ticket>> GetWaitingTicketsAsync(Guid queueId, int take, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                queue_id as "QueueId",
                ticket_number as "TicketNumber",
                status as "Status",
                priority as "Priority",
                patient_name as "PatientName",
                notes as "Notes",
                created_at as "CreatedAt",
                started_at as "StartedAt",
                ended_at as "EndedAt"
            from tickets
            where queue_id = @QueueId
              and status = @WaitingStatus
            order by priority desc, created_at asc
            limit @Take;
        """;

        var result = (await conn.QueryAsync<Ticket>(sql, new
        {
            QueueId = queueId,
            WaitingStatus = (int)TicketStatus.Waiting,
            Take = take
        }, tx)).ToList();

        for (var i = 0; i < result.Count; i++)
            result[i].Status = (TicketStatus)Convert.ToInt32(result[i].Status);

        return result;
    }

    public async Task<Ticket?> GetCurrentTicketAsync(Guid queueId, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                queue_id as "QueueId",
                ticket_number as "TicketNumber",
                status as "Status",
                priority as "Priority",
                patient_name as "PatientName",
                notes as "Notes",
                created_at as "CreatedAt",
                started_at as "StartedAt",
                ended_at as "EndedAt"
            from tickets
            where queue_id = @QueueId
              and status = @InProgressStatus
            order by started_at desc nulls last, created_at asc
            limit 1;
        """;

        var ticket = await conn.QueryFirstOrDefaultAsync<Ticket>(sql, new
        {
            QueueId = queueId,
            InProgressStatus = (int)TicketStatus.InProgress
        }, tx);

        if (ticket is null) return null;

        ticket.Status = (TicketStatus)Convert.ToInt32(ticket.Status);
        return ticket;
    }

    public async Task<int> AcceptTicketAsync(Guid ticketId, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            update tickets
            set
                status = @InProgressStatus,
                started_at = now()
            where id = @TicketId
              and status = @WaitingStatus;
        """;

        return await conn.ExecuteAsync(sql, new
        {
            TicketId = ticketId,
            WaitingStatus = (int)TicketStatus.Waiting,
            InProgressStatus = (int)TicketStatus.InProgress
        }, tx);
    }

    public async Task<int> FinishTicketAsync(Guid ticketId, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            update tickets
            set
                status = @DoneStatus,
                ended_at = now()
            where id = @TicketId
              and status = @InProgressStatus;
        """;

        return await conn.ExecuteAsync(sql, new
        {
            TicketId = ticketId,
            InProgressStatus = (int)TicketStatus.InProgress,
            DoneStatus = (int)TicketStatus.Done
        }, tx);
    }
}
