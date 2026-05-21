namespace ProductionTracking.Domain.Entities;

public class WindowMovement
{
    public long Id { get; set; }
    public int WindowId { get; set; }
    public byte? FromStationId { get; set; }
    public string? FromStationCode { get; set; }
    public byte? ToStationId { get; set; }
    public string? ToStationCode { get; set; }
    public string ActionCode { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int PerformedByUserId { get; set; }
    public string PerformedByDisplayName { get; set; } = string.Empty;
    public DateTime PerformedAtUtc { get; set; }
}
