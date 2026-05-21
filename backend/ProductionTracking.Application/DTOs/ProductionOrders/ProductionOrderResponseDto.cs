namespace ProductionTracking.Application.DTOs.ProductionOrders;

public record ProductionOrderResponseDto(
    int Id,
    string OrderNumber,
    string? Description,
    int PlannedWindowCount,
    string StatusCode,
    DateTime CreatedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    int ActualWindowCount,
    int CompletedWindowCount);
