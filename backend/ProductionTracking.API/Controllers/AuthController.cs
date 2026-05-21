using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductionTracking.API.Extensions;
using ProductionTracking.API.Models;
using ProductionTracking.Application.DTOs.Auth;
using ProductionTracking.Application.Services;

namespace ProductionTracking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequestDto> _validator;

    public AuthController(IAuthService authService, IValidator<LoginRequestDto> validator)
    {
        _authService = authService;
        _validator = validator;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateRequestAsync(request);
        if (validation is not null)
            return validation;

        var response = await _authService.LoginAsync(request, cancellationToken);
        return Ok(new ApiResponse<LoginResponseDto>(true, response));
    }
}
