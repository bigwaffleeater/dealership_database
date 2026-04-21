using DealershipService.Data;
using DealershipService.Models;
using Microsoft.EntityFrameworkCore;

namespace DealershipService.Services;

public class CustomerService
{
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Customer> AddCustomerAsync(string firstName, string lastName, string phoneNumber)
    {
        // Prevent duplicate accounts under the same phone number
        bool exists = await _db.Customers
            .AnyAsync(c => c.PhoneNumber == phoneNumber);

        if (exists)
            throw new InvalidOperationException($"A customer with phone number '{phoneNumber}' already exists.");

        var customer = new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        return customer;
    }

    public async Task<Customer?> FindByPhoneAsync(string phoneNumber)
    {
        return await _db.Customers
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _db.Customers
            .Include(c => c.Vehicles)
            .OrderBy(c => c.LastName)
            .ToListAsync();
    }
}