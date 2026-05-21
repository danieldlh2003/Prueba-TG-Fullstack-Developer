using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Interfaces.Persistence;

public interface IProductionOrderRepository
{
    Task<int> CreateAsync(string orderNumber, string? description, int plannedWindowCount, int? createdByUserId, CancellationToken cancellationToken = default);
    Task<ProductionOrder?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductionOrder>> GetAllAsync(string? statusCode, CancellationToken cancellationToken = default);
}
