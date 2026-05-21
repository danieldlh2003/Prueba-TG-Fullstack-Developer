namespace ProductionTracking.Domain.Entities;

public class ProductionOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PlannedWindowCount { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public int? CreatedByUserId { get; set; }
    public int ActualWindowCount { get; set; }
    public int CompletedWindowCount { get; set; }
}
