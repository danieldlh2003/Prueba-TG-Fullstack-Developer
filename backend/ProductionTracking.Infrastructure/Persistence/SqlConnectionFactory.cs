using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ProductionTracking.Infrastructure.Persistence;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}

public class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ProductionTracking")
            ?? throw new InvalidOperationException("Connection string 'ProductionTracking' no configurada.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
