namespace ProductionTracking.Application.DTOs.ProductionOrders;

public record CreateProductionOrderRequestDto(
    string OrderNumber,
    string? Description,
    int PlannedWindowCount);
