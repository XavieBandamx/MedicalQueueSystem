using System.Data;
using MedicalQueueSystem.DAL.Infrastructure;
using Npgsql;

namespace MedicalQueueSystem.DAL.Infrastructure;
public sealed class NpgsqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public NpgsqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection()
        => new NpgsqlConnection(_connectionString);
}
