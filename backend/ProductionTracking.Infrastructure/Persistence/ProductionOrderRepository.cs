using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Infrastructure.Persistence;

public class ProductionOrderRepository : IProductionOrderRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public ProductionOrderRepository(ISqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    public async Task<int> CreateAsync(string orderNumber, string? description, int plannedWindowCount, int? createdByUserId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@OrderNumber", orderNumber);
            parameters.Add("@Description", description);
            parameters.Add("@PlannedWindowCount", plannedWindowCount);
            parameters.Add("@CreatedByUserId", createdByUserId);
            parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                new CommandDefinition(
                    "dbo.usp_ProductionOrder_Create",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken));

            return parameters.Get<int>("@NewId");
        }
        catch (SqlException ex)
        {
            SqlExceptionHelper.ThrowIfBusinessError(ex);
            throw;
        }
    }

    public async Task<ProductionOrder?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<ProductionOrder>(
            new CommandDefinition(
                "dbo.usp_ProductionOrder_GetById",
                new { Id = id },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ProductionOrder>> GetAllAsync(string? statusCode, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var result = await connection.QueryAsync<ProductionOrder>(
            new CommandDefinition(
                "dbo.usp_ProductionOrder_GetAll",
                new { StatusCode = statusCode },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));
        return result.ToList();
    }
}
