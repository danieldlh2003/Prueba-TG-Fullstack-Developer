namespace ProductionTracking.Application.DTOs.Windows;

public record AdvanceStationRequestDto(
    string StationCode,
    string ActionCode,
    string? Notes);
