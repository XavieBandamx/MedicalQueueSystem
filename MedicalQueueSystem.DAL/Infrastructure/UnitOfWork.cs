using System.Data;
using MedicalQueueSystem.DAL.Infrastructure;

namespace MedicalQueueSystem.DAL.Infrastructure;
public sealed class UnitOfWork : IAsyncDisposable
{
    private readonly IDbConnectionFactory _connectionFactory;

    public IDbConnection Connection { get; }
    public IDbTransaction Transaction { get; private set; }

    public UnitOfWork(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
        Connection = _connectionFactory.CreateConnection();
        Connection.Open();
        Transaction = Connection.BeginTransaction();
    }

    public void Commit()
    {
        Transaction.Commit();
        Transaction.Dispose();
        Transaction = Connection.BeginTransaction();
    }

    public void Rollback()
    {
        Transaction.Rollback();
        Transaction.Dispose();
        Transaction = Connection.BeginTransaction();
    }

    public async ValueTask DisposeAsync()
    {
        Transaction.Dispose();
        if (Connection is IDisposable disposable)
            disposable.Dispose();

        await Task.CompletedTask;
    }
}
