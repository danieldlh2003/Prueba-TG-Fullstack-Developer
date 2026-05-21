namespace ProductionTracking.Domain.Entities;

public class Station
{
    public byte Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public byte SequenceOrder { get; set; }
    public bool IsActive { get; set; }
}
