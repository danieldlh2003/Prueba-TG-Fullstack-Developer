using ProductionTracking.Application.Common;
using ProductionTracking.Application.DTOs.ProductionOrders;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Application.Mappings;
using ProductionTracking.Domain.Exceptions;

namespace ProductionTracking.Application.Services;

public interface IProductionOrderService
{
    Task<ProductionOrderResponseDto> CreateAsync(CreateProductionOrderRequestDto request, CancellationToken cancellationToken = default);
    Task<ProductionOrderResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductionOrderResponseDto>> GetAllAsync(string? statusCode, CancellationToken cancellationToken = default);
}

public class ProductionOrderService : IProductionOrderService
{
    private readonly IProductionOrderRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public ProductionOrderService(IProductionOrderRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<ProductionOrderResponseDto> CreateAsync(CreateProductionOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        var id = await _repository.CreateAsync(
            request.OrderNumber.Trim(),
            request.Description?.Trim(),
            request.PlannedWindowCount,
            _currentUser.UserId,
            cancellationToken);

        return (await GetByIdAsync(id, cancellationToken))!;
    }

    public async Task<ProductionOrderResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            throw new NotFoundException("Orden de producción", id);

        return order.ToDto();
    }

    public async Task<IReadOnlyList<ProductionOrderResponseDto>> GetAllAsync(string? statusCode, CancellationToken cancellationToken = default)
    {
        var orders = await _repository.GetAllAsync(statusCode, cancellationToken);
        return orders.Select(o => o.ToDto()).ToList();
    }
}
