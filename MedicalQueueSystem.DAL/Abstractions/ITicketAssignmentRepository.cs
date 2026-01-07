using System.Data;
using MedicalQueueSystem.Entity.Models;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface ITicketAssignmentRepository
{
    Task<Guid> InsertAsync(TicketAssignment assignment, IDbConnection conn, IDbTransaction tx);

    Task<IReadOnlyList<TicketAssignment>> GetByTicketAsync(Guid ticketId, IDbConnection conn, IDbTransaction? tx = null);

    Task<bool> ExistsAsync(Guid ticketId, Guid doctorId, IDbConnection conn, IDbTransaction? tx = null);
}
