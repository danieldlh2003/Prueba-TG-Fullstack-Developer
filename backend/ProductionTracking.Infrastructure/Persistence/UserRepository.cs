using Dapper;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Infrastructure.Persistence;

public class UserRepository : IUserRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public UserRepository(ISqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public async Task<UserAccount?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<UserAccount>(
            new CommandDefinition(
                "dbo.usp_User_GetByUsername",
                new { Username = username },
                commandType: System.Data.CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }
}
