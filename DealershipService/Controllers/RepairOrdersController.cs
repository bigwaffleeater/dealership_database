using DealershipService.Services;
using Microsoft.AspNetCore.Mvc;

namespace DealershipService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairOrdersController : ControllerBase
{
    private readonly RepairOrderService _repairOrderService;

    public RepairOrdersController(RepairOrderService repairOrderService)
    {
        _repairOrderService = repairOrderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRepairOrder([FromBody] CreateRepairOrderRequest request)
    {
        if (request.VehicleId <= 0)
            return BadRequest("Valid vehicle ID is required.");

        try
        {
            var ro = await _repairOrderService.CreateRepairOrderAsync(request.VehicleId);

            return CreatedAtAction(
                nameof(GetByNumber),
                new { roNumber = ro.RONumber },
                new
                {
                    id = ro.Id,
                    roNumber = ro.RONumber,
                    status = ro.Status,
                    createdAt = ro.CreatedAt,
                    vehicleId = ro.VehicleId
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{roNumber}")]
    public async Task<IActionResult> GetByNumber(string roNumber)
    {
        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);

        if (ro == null)
            return NotFound($"Repair order '{roNumber}' not found.");

        return Ok(new
        {
            id = ro.Id,
            roNumber = ro.RONumber,
            status = ro.Status,
            createdAt = ro.CreatedAt,
            vehicle = new
            {
                id = ro.Vehicle.Id,
                vin = ro.Vehicle.VIN,
                description = ro.Vehicle.Description
            },
            lines = ro.Lines
                .OrderBy(l => l.LineNumber)
                .Select(l => new
                {
                    id = l.Id,
                    lineNumber = l.LineNumber,
                    concern = l.Concern,
                    status = l.Status
                })
        });
    }

    [HttpGet("{roNumber}/lines")]
    public async Task<IActionResult> GetLines(string roNumber)
    {
        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);

        if (ro == null)
            return NotFound($"Repair order '{roNumber}' not found.");

        return Ok(ro.Lines
            .OrderBy(l => l.LineNumber)
            .Select(l => new
            {
                id = l.Id,
                lineNumber = l.LineNumber,
                concern = l.Concern,
                status = l.Status
            }));
    }

    [HttpPost("{roNumber}/lines")]
    public async Task<IActionResult> AddLine(string roNumber, [FromBody] AddLaborLineRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Concern))
            return BadRequest("Concern is required.");

        if (request.Concern.Trim().Equals("string", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Please enter a real concern, not the Swagger placeholder.");

        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
            return NotFound($"Repair order '{roNumber}' not found.");

        try
        {
            var line = await _repairOrderService.AddLineAsync(ro.Id, request.Concern.Trim());

            return Ok(new
            {
                id = line.Id,
                lineNumber = line.LineNumber,
                concern = line.Concern,
                status = line.Status,
                repairOrderId = line.RepairOrderId,
                roNumber = ro.RONumber
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{roNumber}/lines/{lineNumber:int}/in-progress")]
    public async Task<IActionResult> MarkLineInProgress(string roNumber, int lineNumber)
    {
        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
            return NotFound($"Repair order '{roNumber}' not found.");

        try
        {
            await _repairOrderService.MarkLineInProgressAsync(ro.Id, lineNumber);
            return Ok($"Line {lineNumber} on {roNumber} marked as In Progress.");
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{roNumber}/lines/{lineNumber:int}/close")]
    public async Task<IActionResult> CloseLine(string roNumber, int lineNumber)
    {
        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
            return NotFound($"Repair order '{roNumber}' not found.");

        try
        {
            await _repairOrderService.CloseLineAsync(ro.Id, lineNumber);
            return Ok($"Line {lineNumber} on {roNumber} closed.");
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{roNumber}/close")]
    public async Task<IActionResult> CloseRepairOrder(string roNumber)
    {
        try
        {
            await _repairOrderService.CloseRepairOrderAsync(roNumber);
            return Ok($"Repair order {roNumber} closed.");
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}

public record CreateRepairOrderRequest(int VehicleId);
public record AddLaborLineRequest(string Concern);