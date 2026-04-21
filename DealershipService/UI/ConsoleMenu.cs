using DealershipService.Services;

namespace DealershipService.UI;

public class ConsoleMenu
{
    private readonly CustomerService _customerService;
    private readonly VehicleService _vehicleService;
    private readonly RepairOrderService _repairOrderService;

    public ConsoleMenu(
        CustomerService customerService,
        VehicleService vehicleService,
        RepairOrderService repairOrderService)
    {
        _customerService = customerService;
        _vehicleService = vehicleService;
        _repairOrderService = repairOrderService;
    }

    public async Task RunAsync()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("   Dealership Service Management System  ");
        Console.WriteLine("==========================================");

        bool running = true;
        while (running)
        {
            PrintMainMenu();
            string? input = Console.ReadLine()?.Trim();

            switch (input)
            {
                case "1": await AddCustomerAsync(); break;
                case "2": await AddVehicleAsync(); break;
                case "3": await CreateRepairOrderAsync(); break;
                case "4": await AddLineToRepairOrderAsync(); break;
                case "5": await SearchByVinAsync(); break;
                case "6": await SearchByPhoneAsync(); break;
                case "7": await ViewRepairOrdersAsync(); break;
                case "0":
                    running = false;
                    Console.WriteLine("\nGoodbye.");
                    break;
                default:
                    Console.WriteLine("\nInvalid option. Please try again.");
                    break;
            }
        }
    }

    private static void PrintMainMenu()
    {
        Console.WriteLine("\n------------------------------------------");
        Console.WriteLine("  1. Add new customer");
        Console.WriteLine("  2. Add vehicle to customer");
        Console.WriteLine("  3. Create repair order");
        Console.WriteLine("  4. Add line to repair order");
        Console.WriteLine("  5. Search by VIN");
        Console.WriteLine("  6. Search by phone number");
        Console.WriteLine("  7. View repair orders for a vehicle");
        Console.WriteLine("  0. Exit");
        Console.WriteLine("------------------------------------------");
        Console.Write("Select an option: ");
    }

    private async Task AddCustomerAsync()
    {
        Console.WriteLine("\n--- Add New Customer ---");
        Console.Write("First name: ");
        string firstName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Last name: ");
        string lastName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Phone number: ");
        string phone = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("All fields are required.");
            return;
        }

        try
        {
            var customer = await _customerService.AddCustomerAsync(firstName, lastName, phone);
            Console.WriteLine($"\nCustomer added: {customer.FullName} (ID: {customer.Id})");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private async Task AddVehicleAsync()
    {
        Console.WriteLine("\n--- Add Vehicle to Customer ---");
        Console.Write("Customer phone number: ");
        string phone = Console.ReadLine()?.Trim() ?? "";

        var customer = await _customerService.FindByPhoneAsync(phone);
        if (customer == null)
        {
            Console.WriteLine("No customer found with that phone number.");
            return;
        }

        Console.WriteLine($"Customer found: {customer.FullName}");

        Console.Write("VIN: ");
        string vin = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Year: ");
        string yearInput = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Make: ");
        string make = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Model: ");
        string model = Console.ReadLine()?.Trim() ?? "";

        if (!int.TryParse(yearInput, out int year))
        {
            Console.WriteLine("Invalid year.");
            return;
        }

        try
        {
            var vehicle = await _vehicleService.AddVehicleAsync(customer.Id, vin, year, make, model);
            Console.WriteLine($"\nVehicle added: {vehicle.Description}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private async Task CreateRepairOrderAsync()
    {
        Console.WriteLine("\n--- Create Repair Order ---");
        Console.Write("VIN: ");
        string vin = Console.ReadLine()?.Trim() ?? "";

        var vehicle = await _vehicleService.FindByVinAsync(vin);
        if (vehicle == null)
        {
            Console.WriteLine("No vehicle found with that VIN.");
            return;
        }

        Console.WriteLine($"Vehicle found: {vehicle.Description}");
        Console.WriteLine($"Customer: {vehicle.Customer.FullName}");

        try
        {
            var ro = await _repairOrderService.CreateRepairOrderAsync(vehicle.Id);
            Console.WriteLine($"\nRepair order created: {ro.RONumber} | Status: {ro.Status}");
            Console.WriteLine("Use option 4 to add lines to this RO.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private async Task AddLineToRepairOrderAsync()
    {
        Console.WriteLine("\n--- Add Line to Repair Order ---");
        Console.Write("RO Number: ");
        string roNumber = Console.ReadLine()?.Trim() ?? "";

        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
        {
            Console.WriteLine("No repair order found with that number.");
            return;
        }

        Console.WriteLine($"RO found: {ro.RONumber} | Vehicle: {ro.Vehicle.Description}");
        Console.WriteLine($"Existing lines: {ro.Lines.Count}");

        Console.Write("Concern: ");
        string concern = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(concern))
        {
            Console.WriteLine("Concern cannot be empty.");
            return;
        }

        try
        {
            var line = await _repairOrderService.AddLineAsync(ro.Id, concern);
            Console.WriteLine($"\nLine {line.LineNumber} added: {line.Concern}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private async Task SearchByVinAsync()
    {
        Console.WriteLine("\n--- Search by VIN ---");
        Console.Write("Enter VIN: ");
        string vin = Console.ReadLine()?.Trim() ?? "";

        var vehicle = await _vehicleService.FindByVinAsync(vin);
        if (vehicle == null)
        {
            Console.WriteLine("No vehicle found.");
            return;
        }

        Console.WriteLine($"\nVehicle:  {vehicle.Description}");
        Console.WriteLine($"Customer: {vehicle.Customer.FullName}");
        Console.WriteLine($"Open ROs: {vehicle.RepairOrders.Count(ro => ro.Status == "Open")}");
    }

    private async Task SearchByPhoneAsync()
    {
        Console.WriteLine("\n--- Search by Phone Number ---");
        Console.Write("Enter phone number: ");
        string phone = Console.ReadLine()?.Trim() ?? "";

        var customer = await _customerService.FindByPhoneAsync(phone);
        if (customer == null)
        {
            Console.WriteLine("No customer found.");
            return;
        }

        Console.WriteLine($"\nCustomer: {customer.FullName}");
        Console.WriteLine($"Vehicles on file: {customer.Vehicles.Count}");

        foreach (var vehicle in customer.Vehicles)
        {
            Console.WriteLine($"  - {vehicle.Description}");
        }
    }

    private async Task ViewRepairOrdersAsync()
    {
        Console.WriteLine("\n--- View Repair Orders for Vehicle ---");
        Console.Write("Enter VIN: ");
        string vin = Console.ReadLine()?.Trim() ?? "";

        var vehicle = await _vehicleService.FindByVinAsync(vin);
        if (vehicle == null)
        {
            Console.WriteLine("No vehicle found.");
            return;
        }

        var orders = await _repairOrderService.GetRepairOrdersForVehicleAsync(vehicle.Id);
        if (orders.Count == 0)
        {
            Console.WriteLine("No repair orders found for this vehicle.");
            return;
        }

        Console.WriteLine($"\nRepair orders for {vehicle.Description}:");
        foreach (var ro in orders)
        {
            Console.WriteLine($"\n  {ro.RONumber} | {ro.Status} | {ro.CreatedAt:MM/dd/yyyy}");
            foreach (var line in ro.Lines.OrderBy(l => l.LineNumber))
            {
                Console.WriteLine($"    Line {line.LineNumber}: {line.Concern} [{line.Status}]");
            }
        }
    }
}