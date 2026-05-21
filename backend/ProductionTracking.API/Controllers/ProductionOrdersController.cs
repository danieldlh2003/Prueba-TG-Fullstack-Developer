using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductionTracking.API.Extensions;
using ProductionTracking.API.Models;
using ProductionTracking.Application.DTOs.ProductionOrders;
using ProductionTracking.Application.DTOs.Windows;
using ProductionTracking.Application.Services;

namespace ProductionTracking.API.Controllers;

[Authorize]
[ApiController]
[Route("api/production-orders")]
public class ProductionOrdersController : ControllerBase
{
    private readonly IProductionOrderService _orderService;
    private readonly IWindowService _windowService;
    private readonly IValidator<CreateProductionOrderRequestDto> _createValidator;
    private readonly IValidator<CreateWindowsBatchRequestDto> _batchValidator;

    public ProductionOrdersController(
        IProductionOrderService orderService,
        IWindowService windowService,
        IValidator<CreateProductionOrderRequestDto> createValidator,
        IValidator<CreateWindowsBatchRequestDto> batchValidator)
    {
        _orderService = orderService;
        _windowService = windowService;
        _createValidator = createValidator;
        _batchValidator = batchValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductionOrderRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateRequestAsync(request);
        if (validation is not null) return validation;

        var result = await _orderService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<ProductionOrderResponseDto>(true, result));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _orderService.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiResponse<ProductionOrderResponseDto>(true, result));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await _orderService.GetAllAsync(status, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<ProductionOrderResponseDto>>(true, result));
    }

    [HttpPost("{id:int}/windows")]
    public async Task<IActionResult> CreateWindows(int id, [FromBody] CreateWindowsBatchRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _batchValidator.ValidateRequestAsync(request);
        if (validation is not null) return validation;

        var result = await _windowService.CreateBatchAsync(id, request, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<WindowResponseDto>>(true, result));
    }

    [HttpGet("{id:int}/windows")]
    public async Task<IActionResult> GetWindows(int id, CancellationToken cancellationToken)
    {
        var result = await _windowService.GetByProductionOrderAsync(id, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<WindowResponseDto>>(true, result));
    }
}
