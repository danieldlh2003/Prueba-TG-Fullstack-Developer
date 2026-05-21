using ProductionTracking.Application.DTOs.Dashboard;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Application.Mappings;

namespace ProductionTracking.Application.Services;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}

public class DashboardService : IDashboardService
{
    private readonly IWindowRepository _windowRepository;

    public DashboardService(IWindowRepository windowRepository) => _windowRepository = windowRepository;

    public async Task<DashboardResponseDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var summary = await _windowRepository.GetDashboardSummaryAsync(cancellationToken);
        return summary.ToDto();
    }
}
