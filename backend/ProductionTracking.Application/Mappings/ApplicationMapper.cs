using ProductionTracking.Application.DTOs.Dashboard;
using ProductionTracking.Application.DTOs.ProductionOrders;
using ProductionTracking.Application.DTOs.Stations;
using ProductionTracking.Application.DTOs.Windows;
using ProductionTracking.Application.Interfaces.Persistence;
using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Mappings;

public static class ApplicationMapper
{
    public static ProductionOrderResponseDto ToDto(this ProductionOrder o) => new(
        o.Id, o.OrderNumber, o.Description, o.PlannedWindowCount, o.StatusCode,
        o.CreatedAtUtc, o.StartedAtUtc, o.CompletedAtUtc, o.ActualWindowCount, o.CompletedWindowCount);

    public static WindowResponseDto ToDto(this WindowItem w) => new(
        w.Id, w.PublicId, w.ProductionOrderId, w.OrderNumber, w.WindowSequence, w.QrPayload,
        w.CurrentStationCode, w.CurrentStationName, w.StatusCode, w.CreatedAtUtc, w.CompletedAtUtc);

    public static WindowMovementResponseDto ToDto(this WindowMovement m) => new(
        m.Id, m.ActionCode, m.FromStationCode, m.ToStationCode, m.Notes,
        m.PerformedByDisplayName, m.PerformedAtUtc);

    public static StationResponseDto ToDto(this Station s) => new(s.Id, s.Code, s.Name, s.SequenceOrder);

    public static DashboardResponseDto ToDto(this DashboardSummary d) => new(
        d.Stations.Select(s => new StationSummaryDto(s.StationId, s.StationCode, s.StationName, s.SequenceOrder, s.WindowsInStation)).ToList(),
        d.ActiveOrders,
        d.PendingWindows,
        d.CompletedToday,
        d.OrderProgress.Select(o => o.ToDto()).ToList());

    public static OrderProgressDto ToDto(this OrderProgressItem o)
    {
        var percent = o.PlannedWindowCount > 0
            ? Math.Round(100m * o.CompletedWindowCount / o.PlannedWindowCount, 1)
            : 0m;
        return new OrderProgressDto(
            o.OrderId, o.OrderNumber, o.StatusCode, o.PlannedWindowCount,
            o.ActualWindowCount, o.CompletedWindowCount, percent);
    }
}
