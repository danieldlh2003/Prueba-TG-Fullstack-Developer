namespace ProductionTracking.Application.DTOs.Windows;

public record WindowResponseDto(
    int Id,
    Guid PublicId,
    int ProductionOrderId,
    string? OrderNumber,
    int WindowSequence,
    string QrPayload,
    string? CurrentStationCode,
    string? CurrentStationName,
    string StatusCode,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);
