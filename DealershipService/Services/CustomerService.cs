using DealershipService.Data;
using DealershipService.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;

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
        firstName = NormalizeName(firstName);
        lastName = NormalizeName(lastName);
        phoneNumber = NormalizePhoneNumber(phoneNumber);

        bool exists = await _db.Customers
            .AnyAsync(c => c.PhoneNumber == phoneNumber);

        if (exists)
            throw new InvalidOperationException(
                $"A customer with phone number '{phoneNumber}' already exists.");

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
        phoneNumber = NormalizePhoneNumber(phoneNumber);

        return await _db.Customers
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _db.Customers
            .Include(c => c.Vehicles)
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync();
    }

    private static string NormalizeName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Name is required.");

        value = value.Trim().ToLowerInvariant();
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value);
    }

    private static string NormalizePhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new InvalidOperationException("Phone number is required.");

        string digitsOnly = Regex.Replace(phoneNumber, @"\D", "");

        if (digitsOnly.Length != 10)
            throw new InvalidOperationException(
                "Phone number must contain exactly 10 digits.");

        return digitsOnly;
    }
}