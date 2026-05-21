namespace ProductionTracking.Application.DTOs.Dashboard;

public record DashboardResponseDto(
    IReadOnlyList<StationSummaryDto> Stations,
    int ActiveOrders,
    int PendingWindows,
    int CompletedToday,
    IReadOnlyList<OrderProgressDto> OrderProgress);

public record OrderProgressDto(
    int OrderId,
    string OrderNumber,
    string StatusCode,
    int PlannedWindowCount,
    int ActualWindowCount,
    int CompletedWindowCount,
    decimal ProgressPercent);

public record StationSummaryDto(
    byte StationId,
    string StationCode,
    string StationName,
    byte SequenceOrder,
    int WindowsInStation);
