namespace ProductionTracking.Domain.Entities;

public class WindowItem
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public int ProductionOrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int WindowSequence { get; set; }
    public string QrPayload { get; set; } = string.Empty;
    public byte? CurrentStationId { get; set; }
    public string? CurrentStationCode { get; set; }
    public string? CurrentStationName { get; set; }
    public byte? CurrentStationSequence { get; set; }
    public byte LastCompletedStationSequence { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}
