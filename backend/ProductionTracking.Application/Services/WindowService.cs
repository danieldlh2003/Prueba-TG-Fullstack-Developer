using ProductionTracking.Application.Common;
using ProductionTracking.Application.DTOs.Windows;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Application.Mappings;
using ProductionTracking.Domain.Enums;
using ProductionTracking.Domain.Exceptions;

namespace ProductionTracking.Application.Services;

public interface IWindowService
{
    Task<IReadOnlyList<WindowResponseDto>> CreateBatchAsync(int productionOrderId, CreateWindowsBatchRequestDto request, CancellationToken cancellationToken = default);
    Task<WindowResponseDto> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WindowResponseDto>> GetByProductionOrderAsync(int productionOrderId, CancellationToken cancellationToken = default);
    Task AdvanceStationAsync(Guid publicId, AdvanceStationRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WindowMovementResponseDto>> GetTraceabilityAsync(Guid publicId, CancellationToken cancellationToken = default);
}

public class WindowService : IWindowService
{
    private readonly IWindowRepository _windowRepository;
    private readonly IWindowMovementRepository _movementRepository;
    private readonly IStationRepository _stationRepository;
    private readonly ICurrentUserService _currentUser;

    public WindowService(
        IWindowRepository windowRepository,
        IWindowMovementRepository movementRepository,
        IStationRepository stationRepository,
        ICurrentUserService currentUser)
    {
        _windowRepository = windowRepository;
        _movementRepository = movementRepository;
        _stationRepository = stationRepository;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<WindowResponseDto>> CreateBatchAsync(
        int productionOrderId,
        CreateWindowsBatchRequestDto request,
        CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        await _windowRepository.CreateBatchAsync(productionOrderId, request.Count, _currentUser.UserId!.Value, cancellationToken);
        var windows = await _windowRepository.GetByProductionOrderAsync(productionOrderId, cancellationToken);
        return windows.Select(w => w.ToDto()).ToList();
    }

    public async Task<WindowResponseDto> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default)
    {
        var window = await _windowRepository.GetByPublicIdAsync(publicId, cancellationToken);
        if (window is null)
            throw new NotFoundException("Ventana", publicId);

        return window.ToDto();
    }

    public async Task<IReadOnlyList<WindowResponseDto>> GetByProductionOrderAsync(int productionOrderId, CancellationToken cancellationToken = default)
    {
        var windows = await _windowRepository.GetByProductionOrderAsync(productionOrderId, cancellationToken);
        return windows.Select(w => w.ToDto()).ToList();
    }

    public async Task AdvanceStationAsync(Guid publicId, AdvanceStationRequestDto request, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        if (request.ActionCode is not (MovementAction.StationStarted or MovementAction.StationCompleted))
            throw new BusinessRuleException("Acción no permitida.");

        var station = await _stationRepository.GetByCodeAsync(request.StationCode, cancellationToken);
        if (station is null)
            throw new NotFoundException("Estación", request.StationCode);

        await _windowRepository.AdvanceStationAsync(
            publicId,
            station.Id,
            _currentUser.UserId!.Value,
            request.ActionCode,
            request.Notes,
            cancellationToken);
    }

    public async Task<IReadOnlyList<WindowMovementResponseDto>> GetTraceabilityAsync(Guid publicId, CancellationToken cancellationToken = default)
    {
        var movements = await _movementRepository.GetByPublicIdAsync(publicId, cancellationToken);
        return movements.Select(m => m.ToDto()).ToList();
    }

    private void EnsureAuthenticated()
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new BusinessRuleException("Usuario no autenticado.");
    }
}
