using System.Data;
using MedicalQueueSystem.Entity.Enums;
using MedicalQueueSystem.Entity.Models;
namespace MedicalQueueSystem.DAL.Tickets;
public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync(IDbConnection connection, IDbTransaction? transaction = null);
    Task<Guid> InsertAsync(Ticket ticket, IDbConnection conn, IDbTransaction tx);

    Task<Ticket?> GetByIdAsync(Guid ticketId, IDbConnection conn, IDbTransaction? tx = null);

    Task<IReadOnlyList<Ticket>> GetWaitingTicketsAsync(Guid queueId, int take, IDbConnection conn, IDbTransaction? tx = null);

    Task<Ticket?> GetCurrentTicketAsync(Guid queueId, IDbConnection conn, IDbTransaction? tx = null);

    Task<int> AcceptTicketAsync(Guid ticketId, IDbConnection conn, IDbTransaction tx);

    Task<int> FinishTicketAsync(Guid ticketId, IDbConnection conn, IDbTransaction tx);
}
