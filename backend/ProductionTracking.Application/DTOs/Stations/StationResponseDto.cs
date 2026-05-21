namespace ProductionTracking.Application.DTOs.Stations;

public record StationResponseDto(byte Id, string Code, string Name, byte SequenceOrder);
