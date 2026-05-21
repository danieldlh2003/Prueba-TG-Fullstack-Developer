namespace ProductionTracking.Application.DTOs.Auth;

public record LoginResponseDto(
    string Token,
    DateTime ExpiresAtUtc,
    int UserId,
    string Username,
    string DisplayName,
    string Role);
