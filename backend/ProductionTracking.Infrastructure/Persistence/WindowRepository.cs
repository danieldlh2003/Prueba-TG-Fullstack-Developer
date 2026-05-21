using Dapper;
using Microsoft.Data.SqlClient;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Infrastructure.Persistence;

public class WindowRepository : IWindowRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public WindowRepository(ISqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public async Task CreateBatchAsync(int productionOrderId, int count, int createdByUserId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                new CommandDefinition(
                    "dbo.usp_Window_CreateBatch",
                    new { ProductionOrderId = productionOrderId, Count = count, CreatedByUserId = createdByUserId },
                    commandType: System.Data.CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }
        catch (SqlException ex)
        {
            SqlExceptionHelper.ThrowIfBusinessError(ex);
            throw;
        }
    }

    public async Task<WindowItem?> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<WindowItem>(
            new CommandDefinition(
                "dbo.usp_Window_GetByPublicId",
                new { PublicId = publicId },
                commandType: System.Data.CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<WindowItem>> GetByProductionOrderAsync(int productionOrderId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var result = await connection.QueryAsync<WindowItem>(
            new CommandDefinition(
                "dbo.usp_Window_GetByProductionOrder",
                new { ProductionOrderId = productionOrderId },
                commandType: System.Data.CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return result.ToList();
    }

    public async Task AdvanceStationAsync(Guid publicId, byte targetStationId, int userId, string actionCode, string? notes, CancellationToken cancellationToken = default)
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                new CommandDefinition(
                    "dbo.usp_Window_AdvanceStation",
                    new
                    {
                        PublicId = publicId,
                        TargetStationId = targetStationId,
                        UserId = userId,
                        ActionCode = actionCode,
                        Notes = notes
                    },
                    commandType: System.Data.CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));
        }
        catch (SqlException ex)
        {
            SqlExceptionHelper.ThrowIfBusinessError(ex);
            throw;
        }
    }

    public async Task<DashboardSummary> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(
            new CommandDefinition(
                "dbo.usp_Window_GetDashboardSummary",
                commandType: System.Data.CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        var stations = (await multi.ReadAsync<StationWorkload>()).ToList();
        var activeOrders = await multi.ReadSingleAsync<int>();
        var pendingWindows = await multi.ReadSingleAsync<int>();
        var completedToday = await multi.ReadSingleAsync<int>();
        var orderProgress = (await multi.ReadAsync<OrderProgressItem>()).ToList();

        return new DashboardSummary
        {
            Stations = stations,
            ActiveOrders = activeOrders,
            PendingWindows = pendingWindows,
            CompletedToday = completedToday,
            OrderProgress = orderProgress
        };
    }
}
