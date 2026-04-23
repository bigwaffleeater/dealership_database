using DealershipService.Services;
using Microsoft.AspNetCore.Mvc;

namespace DealershipService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly VehicleService _vehicleService;
    private readonly CustomerService _customerService;

    public VehiclesController(VehicleService vehicleService, CustomerService customerService)
    {
        _vehicleService = vehicleService;
        _customerService = customerService;
    }

    [HttpPost]
    public async Task<IActionResult> AddVehicle([FromBody] CreateVehicleRequest request)
    {
        if (request.CustomerId <= 0 ||
            string.IsNullOrWhiteSpace(request.VIN) ||
            request.Year <= 0 ||
            string.IsNullOrWhiteSpace(request.Make) ||
            string.IsNullOrWhiteSpace(request.Model))
        {
            return BadRequest("All fields are required.");
        }

        try
        {
            var vehicle = await _vehicleService.AddVehicleAsync(
                request.CustomerId,
                request.VIN,
                request.Year,
                request.Make,
                request.Model);

            return CreatedAtAction(nameof(GetByVin),
                new { vin = vehicle.VIN },
                new
                {
                    id = vehicle.Id,
                    vin = vehicle.VIN,
                    year = vehicle.Year,
                    make = vehicle.Make,
                    model = vehicle.Model,
                    customerId = vehicle.CustomerId
                });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{vin}")]
    public async Task<IActionResult> GetByVin(string vin)
    {
        var vehicle = await _vehicleService.FindByVinAsync(vin);

        if (vehicle == null)
            return NotFound($"No vehicle found with VIN '{vin}'.");

        return Ok(new
        {
            id = vehicle.Id,
            vin = vehicle.VIN,
            year = vehicle.Year,
            make = vehicle.Make,
            model = vehicle.Model,
            customer = new
            {
                id = vehicle.Customer.Id,
                fullName = vehicle.Customer.FullName,
                phoneNumber = vehicle.Customer.PhoneNumber
            },
            repairOrderCount = vehicle.RepairOrders.Count
        });
    }

    [HttpGet("customer/{customerId:int}")]
    public async Task<IActionResult> GetForCustomer(int customerId)
    {
        var vehicles = await _vehicleService.GetVehiclesForCustomerAsync(customerId);

        return Ok(vehicles.Select(v => new
        {
            id = v.Id,
            vin = v.VIN,
            year = v.Year,
            make = v.Make,
            model = v.Model,
            repairOrderCount = v.RepairOrders.Count
        }));
    }
    [HttpGet("by-phone")]
    public async Task<IActionResult> GetByCustomerPhone([FromQuery] string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return BadRequest("Phone number is required.");

        var customer = await _customerService.FindByPhoneAsync(phone);

        if (customer == null)
            return NotFound($"No customer found with phone number '{phone}'.");

        var vehicles = await _vehicleService.GetVehiclesForCustomerAsync(customer.Id);

        return Ok(new
        {
            customer = new
            {
                id = customer.Id,
                fullName = customer.FullName,
                phoneNumber = customer.PhoneNumber
            },
            vehicles = vehicles.Select(v => new
            {
                id = v.Id,
                vin = v.VIN,
                year = v.Year,
                make = v.Make,
                model = v.Model,
                repairOrderCount = v.RepairOrders.Count
            })
        });
    }
}

public record CreateVehicleRequest(
    int CustomerId,
    string VIN,
    int Year,
    string Make,
    string Model);