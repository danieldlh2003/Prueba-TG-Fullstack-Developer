using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProductionTracking.API.Models;

namespace ProductionTracking.API.Extensions;

public static class ValidationExtensions
{
    public static async Task<IActionResult?> ValidateRequestAsync<T>(this IValidator<T> validator, T instance)
    {
        var result = await validator.ValidateAsync(instance);
        if (result.IsValid)
            return null;

        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        return new BadRequestObjectResult(new ApiErrorResponse(false, "Error de validación.", errors));
    }
}
