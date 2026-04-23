using DealershipService.Services;
using Microsoft.AspNetCore.Mvc;

namespace DealershipService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _customerService.GetAllCustomersAsync();
        return Ok(customers.Select(c => new
        {
            id = c.Id,
            fullName = c.FullName,
            phoneNumber = c.PhoneNumber,
            vehicleCount = c.Vehicles.Count
        }));
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchByPhone([FromQuery] string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return BadRequest("Phone number is required.");

        var customer = await _customerService.FindByPhoneAsync(phone);
        if (customer == null)
            return NotFound($"No customer found with phone number '{phone}'.");

        return Ok(new
        {
            id = customer.Id,
            fullName = customer.FullName,
            phoneNumber = customer.PhoneNumber,
            vehicles = customer.Vehicles.Select(v => new
            {
                vin = v.VIN,
                description = v.Description
            })
        });
    }

    [HttpPost]
    public async Task<IActionResult> AddCustomer([FromBody] CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.PhoneNumber))
            return BadRequest("All fields are required.");

        try
        {
            var customer = await _customerService.AddCustomerAsync(
                request.FirstName,
                request.LastName,
                request.PhoneNumber);

            return CreatedAtAction(nameof(SearchByPhone),
                new { phone = customer.PhoneNumber },
                new
                {
                    id = customer.Id,
                    fullName = customer.FullName,
                    phoneNumber = customer.PhoneNumber
                });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}

// Request model — defines what the POST body should look like
public record CreateCustomerRequest(
    string FirstName,
    string LastName,
    string PhoneNumber);