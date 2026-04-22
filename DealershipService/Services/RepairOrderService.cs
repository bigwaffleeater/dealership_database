using DealershipService.Data;
using DealershipService.Models;
using Microsoft.EntityFrameworkCore;

namespace DealershipService.Services;

public class RepairOrderService
{
    private readonly AppDbContext _db;

    public RepairOrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<RepairOrder> CreateRepairOrderAsync(int vehicleId)
    {
        bool vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);

        if (!vehicleExists)
            throw new InvalidOperationException($"No vehicle found with ID {vehicleId}.");

        var ro = new RepairOrder
        {
            RONumber = GenerateRONumber(),
            Status = "Open",
            CreatedAt = DateTime.UtcNow,
            VehicleId = vehicleId
        };

        _db.RepairOrders.Add(ro);
        await _db.SaveChangesAsync();

        return ro;
    }

    public async Task<LaborLine> AddLineAsync(int repairOrderId, string concern)
    {
        var ro = await _db.RepairOrders
            .FirstOrDefaultAsync(ro => ro.Id == repairOrderId);

        if (ro == null)
            throw new InvalidOperationException($"No repair order found with ID {repairOrderId}.");

        // Locked ROs cannot be modified
        if (ro.Status == "Closed")
            throw new InvalidOperationException(
                $"Cannot add lines to a closed repair order.");

        int nextLineNumber = await _db.LaborLines
            .Where(l => l.RepairOrderId == repairOrderId)
            .CountAsync() + 1;

        var line = new LaborLine
        {
            RepairOrderId = repairOrderId,
            LineNumber = nextLineNumber,
            Concern = concern,
            Status = "Open"
        };

        _db.LaborLines.Add(line);
        await _db.SaveChangesAsync();

        return line;
    }
    public async Task<List<RepairOrder>> GetRepairOrdersForVehicleAsync(int vehicleId)
    {
        return await _db.RepairOrders
            .Where(ro => ro.VehicleId == vehicleId)
            .Include(ro => ro.Lines)
            .OrderByDescending(ro => ro.CreatedAt)
            .ToListAsync();
    }

    public async Task<RepairOrder?> GetRepairOrderByNumberAsync(string roNumber)
    {
        return await _db.RepairOrders
            .Include(ro => ro.Vehicle)
            .Include(ro => ro.Lines)
            .FirstOrDefaultAsync(ro => ro.RONumber == roNumber);
    }

    private string GenerateRONumber()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var uniquePart = DateTime.UtcNow.Ticks.ToString()[^4..];
        return $"RO-{datePart}-{uniquePart}";
    }

    public async Task CloseLineAsync(int repairOrderId, int lineNumber)
    {
        var line = await _db.LaborLines
            .FirstOrDefaultAsync(l => l.RepairOrderId == repairOrderId 
                                && l.LineNumber == lineNumber);

        if (line == null)
            throw new InvalidOperationException(
                $"Line {lineNumber} not found on this repair order.");

        if (line.Status == "Closed")
            throw new InvalidOperationException(
                $"Line {lineNumber} is already closed.");

        line.Status = "Closed";
        await _db.SaveChangesAsync();
    }

    public async Task MarkLineInProgressAsync(int repairOrderId, int lineNumber)
    {
        var line = await _db.LaborLines
            .FirstOrDefaultAsync(l => l.RepairOrderId == repairOrderId
                                && l.LineNumber == lineNumber);

        var ro = await _db.RepairOrders
            .FirstOrDefaultAsync(r => r.Id == repairOrderId);

        if (ro?.Status == "Closed")
            throw new InvalidOperationException("Cannot modify lines on a closed repair order.");

        if (line == null)
            throw new InvalidOperationException(
                $"Line {lineNumber} not found on this repair order.");

        if (line.Status == "In Progress")
            throw new InvalidOperationException(
                $"Line {lineNumber} is already in progress.");

        if (line.Status == "Closed")
            throw new InvalidOperationException(
                $"Line {lineNumber} is already closed and cannot be reopened.");

        line.Status = "In Progress";
        await _db.SaveChangesAsync();
    }

    public async Task CloseRepairOrderAsync(string roNumber)
    {
        var ro = await _db.RepairOrders
            .Include(r => r.Lines)
            .FirstOrDefaultAsync(r => r.RONumber == roNumber);

        if (ro == null)
            throw new InvalidOperationException(
                $"Repair order {roNumber} not found.");

        if (ro.Status == "Closed")
            throw new InvalidOperationException(
                $"Repair order {roNumber} is already closed.");

        // SA cannot close an RO with open lines — mirrors real dealership workflow
        var openLines = ro.Lines.Where(l => l.Status != "Closed").ToList();
        if (openLines.Any())
            throw new InvalidOperationException(
                $"Cannot close RO — {openLines.Count} line(s) still open: " +
                string.Join(", ", openLines.Select(l => $"Line {l.LineNumber}")));

        ro.Status = "Closed";
        await _db.SaveChangesAsync();
    }

    
}