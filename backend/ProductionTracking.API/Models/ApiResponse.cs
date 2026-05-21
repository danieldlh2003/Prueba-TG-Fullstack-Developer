namespace ProductionTracking.API.Models;

public record ApiResponse<T>(bool Success, T? Data, string? Message = null);

public record ApiErrorResponse(bool Success, string Message, object? Errors = null);
