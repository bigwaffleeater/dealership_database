using DealershipService.Data;
using DealershipService.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;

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
        bool customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists)
            throw new InvalidOperationException($"No customer found with ID {customerId}.");

        vin = NormalizeVin(vin);
        make = NormalizeVehicleText(make);
        model = NormalizeVehicleText(model);

        bool exists = await _db.Vehicles
            .AnyAsync(v => v.VIN == vin);

        if (exists)
            throw new InvalidOperationException($"A vehicle with VIN '{vin}' already exists.");

        var vehicle = new Vehicle
        {
            CustomerId = customerId,
            VIN = vin,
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
        vin = NormalizeVin(vin);

        return await _db.Vehicles
            .Include(v => v.Customer)
            .Include(v => v.RepairOrders)
            .FirstOrDefaultAsync(v => v.VIN == vin);
    }

    public async Task<List<Vehicle>> GetVehiclesForCustomerAsync(int customerId)
    {
        return await _db.Vehicles
            .Where(v => v.CustomerId == customerId)
            .Include(v => v.RepairOrders)
            .ToListAsync();
    }

    private static string NormalizeVehicleText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Vehicle make/model is required.");

        value = value.Trim().ToLowerInvariant();
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value);
    }

    private static string NormalizeVin(string vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
            throw new InvalidOperationException("VIN is required.");

        vin = vin.Trim().ToUpperInvariant();

        if (vin.Length != 17)
            throw new InvalidOperationException("VIN must be exactly 17 characters.");

        if (Regex.IsMatch(vin, @"[IOQ]"))
            throw new InvalidOperationException("VIN cannot contain the letters I, O, or Q.");

        if (!Regex.IsMatch(vin, @"^[A-Z0-9]+$"))
            throw new InvalidOperationException("VIN must contain only letters and numbers.");

        return vin;
    }
}