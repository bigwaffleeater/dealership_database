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
        bool roExists = await _db.RepairOrders.AnyAsync(ro => ro.Id == repairOrderId);

        if (!roExists)
            throw new InvalidOperationException($"No repair order found with ID {repairOrderId}.");

        // Auto-increment line number within this RO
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
}