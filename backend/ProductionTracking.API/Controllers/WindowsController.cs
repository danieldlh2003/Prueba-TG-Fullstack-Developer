using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductionTracking.API.Extensions;
using ProductionTracking.API.Models;
using ProductionTracking.Application.DTOs.Windows;
using ProductionTracking.Application.Interfaces.Services;
using ProductionTracking.Application.Services;

namespace ProductionTracking.API.Controllers;

[Authorize]
[ApiController]
[Route("api/windows")]
public class WindowsController : ControllerBase
{
    private readonly IWindowService _windowService;
    private readonly IQrCodeService _qrCodeService;
    private readonly IValidator<AdvanceStationRequestDto> _advanceValidator;

    public WindowsController(
        IWindowService windowService,
        IQrCodeService qrCodeService,
        IValidator<AdvanceStationRequestDto> advanceValidator)
    {
        _windowService = windowService;
        _qrCodeService = qrCodeService;
        _advanceValidator = advanceValidator;
    }

    [HttpGet("{publicId:guid}")]
    public async Task<IActionResult> GetByPublicId(Guid publicId, CancellationToken cancellationToken)
    {
        var result = await _windowService.GetByPublicIdAsync(publicId, cancellationToken);
        return Ok(new ApiResponse<WindowResponseDto>(true, result));
    }

    [HttpPost("{publicId:guid}/advance")]
    public async Task<IActionResult> Advance(Guid publicId, [FromBody] AdvanceStationRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _advanceValidator.ValidateRequestAsync(request);
        if (validation is not null) return validation;

        await _windowService.AdvanceStationAsync(publicId, request, cancellationToken);
        var updated = await _windowService.GetByPublicIdAsync(publicId, cancellationToken);
        return Ok(new ApiResponse<WindowResponseDto>(true, updated));
    }

    [HttpGet("{publicId:guid}/traceability")]
    public async Task<IActionResult> GetTraceability(Guid publicId, CancellationToken cancellationToken)
    {
        var result = await _windowService.GetTraceabilityAsync(publicId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<WindowMovementResponseDto>>(true, result));
    }

    [HttpGet("{publicId:guid}/qr")]
    public async Task<IActionResult> GetQr(Guid publicId, CancellationToken cancellationToken)
    {
        var window = await _windowService.GetByPublicIdAsync(publicId, cancellationToken);
        var png = _qrCodeService.GeneratePng(window.QrPayload);
        return File(png, "image/png");
    }
}
