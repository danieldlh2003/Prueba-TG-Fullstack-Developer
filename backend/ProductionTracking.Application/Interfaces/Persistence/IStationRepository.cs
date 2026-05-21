using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Interfaces.Persistence;

public interface IStationRepository
{
    Task<IReadOnlyList<Station>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Station?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}
