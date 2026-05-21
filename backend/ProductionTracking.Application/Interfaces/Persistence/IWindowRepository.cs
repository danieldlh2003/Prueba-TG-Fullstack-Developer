using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Interfaces.Persistence;

public interface IWindowRepository
{
    Task CreateBatchAsync(int productionOrderId, int count, int createdByUserId, CancellationToken cancellationToken = default);
    Task<WindowItem?> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WindowItem>> GetByProductionOrderAsync(int productionOrderId, CancellationToken cancellationToken = default);
    Task AdvanceStationAsync(Guid publicId, byte targetStationId, int userId, string actionCode, string? notes, CancellationToken cancellationToken = default);
    Task<DashboardSummary> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
}

public class DashboardSummary
{
    public IReadOnlyList<StationWorkload> Stations { get; init; } = [];
    public int ActiveOrders { get; set; }
    public int PendingWindows { get; set; }
    public int CompletedToday { get; set; }
    public IReadOnlyList<OrderProgressItem> OrderProgress { get; init; } = [];
}

public class OrderProgressItem
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string StatusCode { get; set; } = string.Empty;
    public int PlannedWindowCount { get; set; }
    public int ActualWindowCount { get; set; }
    public int CompletedWindowCount { get; set; }
}

public class StationWorkload
{
    public byte StationId { get; set; }
    public string StationCode { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public byte SequenceOrder { get; set; }
    public int WindowsInStation { get; set; }
}
