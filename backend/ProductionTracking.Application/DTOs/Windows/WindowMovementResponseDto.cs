namespace ProductionTracking.Application.DTOs.Windows;

public record WindowMovementResponseDto(
    long Id,
    string ActionCode,
    string? FromStationCode,
    string? ToStationCode,
    string? Notes,
    string PerformedByDisplayName,
    DateTime PerformedAtUtc);
