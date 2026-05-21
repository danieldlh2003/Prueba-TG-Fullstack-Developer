using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductionTracking.API.Models;
using ProductionTracking.Application.DTOs.Stations;
using ProductionTracking.Application.Services;

namespace ProductionTracking.API.Controllers;

[Authorize]
[ApiController]
[Route("api/stations")]
public class StationsController : ControllerBase
{
    private readonly IStationService _stationService;

    public StationsController(IStationService stationService) => _stationService = stationService;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _stationService.GetAllAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<StationResponseDto>>(true, result));
    }
}
