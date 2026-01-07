using System.Data;
using Dapper;
using MedicalQueueSystem.DAL.Abstractions;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Repositories;

public sealed class TicketAssignmentRepository : ITicketAssignmentRepository
{
    public async Task<Guid> InsertAsync(TicketAssignment assignment, IDbConnection conn, IDbTransaction tx)
    {
        const string sql = """
            insert into ticket_assignments (id, ticket_id, doctor_id, joined_at)
            values (@Id, @TicketId, @DoctorId, @JoinedAt);
        """;

        var id = assignment.Id == Guid.Empty ? Guid.NewGuid() : assignment.Id;
        assignment.Id = id;

        await conn.ExecuteAsync(sql, new
        {
            assignment.Id,
            assignment.TicketId,
            assignment.DoctorId,
            assignment.JoinedAt
        }, tx);

        return id;
    }

    public async Task<IReadOnlyList<TicketAssignment>> GetByTicketAsync(Guid ticketId, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select
                id as "Id",
                ticket_id as "TicketId",
                doctor_id as "DoctorId",
                joined_at as "JoinedAt"
            from ticket_assignments
            where ticket_id = @TicketId
            order by joined_at asc;
        """;

        var result = await conn.QueryAsync<TicketAssignment>(sql, new { TicketId = ticketId }, tx);
        return result.ToList();
    }

    public async Task<bool> ExistsAsync(Guid ticketId, Guid doctorId, IDbConnection conn, IDbTransaction? tx = null)
    {
        const string sql = """
            select exists (
                select 1
                from ticket_assignments
                where ticket_id = @TicketId
                  and doctor_id = @DoctorId
            );
        """;

        return await conn.ExecuteScalarAsync<bool>(sql, new { TicketId = ticketId, DoctorId = doctorId }, tx);
    }
}
