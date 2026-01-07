using System.Data;

namespace MedicalQueueSystem.DAL.Abstractions;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
