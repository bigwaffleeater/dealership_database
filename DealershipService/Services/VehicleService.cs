using DealershipService.Data;
using DealershipService.Models;
using Microsoft.EntityFrameworkCore;

namespace DealershipService.Services;

public class VehicleService
{
    private readonly AppDbContext _db;

    public VehicleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Vehicle> AddVehicleAsync(int customerId, string vin, int year, string make, string model)
    {
        // VINs are globally unique — if it's already in the system, something is wrong
        bool exists = await _db.Vehicles
            .AnyAsync(v => v.VIN == vin);

        if (exists)
            throw new InvalidOperationException($"A vehicle with VIN '{vin}' already exists.");

        var vehicle = new Vehicle
        {
            CustomerId = customerId,
            VIN = vin.ToUpper(), // VINs are always uppercase
            Year = year,
            Make = make,
            Model = model
        };

        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync();

        return vehicle;
    }

    public async Task<Vehicle?> FindByVinAsync(string vin)
    {
        return await _db.Vehicles
            .Include(v => v.Customer)
            .Include(v => v.RepairOrders)
            .FirstOrDefaultAsync(v => v.VIN == vin.ToUpper());
    }

    public async Task<List<Vehicle>> GetVehiclesForCustomerAsync(int customerId)
    {
        return await _db.Vehicles
            .Where(v => v.CustomerId == customerId)
            .Include(v => v.RepairOrders)
            .ToListAsync();
    }
}