using Dapper;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Infrastructure.Persistence;

public class StationRepository : IStationRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public StationRepository(ISqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public async Task<IReadOnlyList<Station>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var result = await connection.QueryAsync<Station>(
            new CommandDefinition(
                "dbo.usp_Station_GetAll",
                commandType: System.Data.CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return result.ToList();
    }

    public async Task<Station?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.FirstOrDefault(s => s.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
    }
}
