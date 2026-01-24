using System.Data;

namespace MedicalQueueSystem.DAL.Infrastructure;
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
