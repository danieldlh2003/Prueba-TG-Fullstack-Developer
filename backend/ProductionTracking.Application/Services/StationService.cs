using ProductionTracking.Application.DTOs.Stations;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Application.Mappings;

namespace ProductionTracking.Application.Services;

public interface IStationService
{
    Task<IReadOnlyList<StationResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
}

public class StationService : IStationService
{
    private readonly IStationRepository _repository;

    public StationService(IStationRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<StationResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var stations = await _repository.GetAllAsync(cancellationToken);
        return stations.Select(s => s.ToDto()).ToList();
    }
}
