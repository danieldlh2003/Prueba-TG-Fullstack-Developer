using Dapper;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Infrastructure.Persistence;

public class WindowMovementRepository : IWindowMovementRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public WindowMovementRepository(ISqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public async Task<IReadOnlyList<WindowMovement>> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var result = await connection.QueryAsync<WindowMovement>(
            new CommandDefinition(
                "dbo.usp_WindowMovement_GetByPublicId",
                new { PublicId = publicId },
                commandType: System.Data.CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return result.ToList();
    }
}
