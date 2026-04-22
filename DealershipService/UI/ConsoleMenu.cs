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
                case "8": await MarkLineInProgressAsync(); break;
                case "9": await CloseLineAsync(); break;
                case "10": await CloseRepairOrderAsync(); break;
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

    // ─── Menu Display ────────────────────────────────────────────────────────

    private static void PrintMainMenu()
    {
        Console.WriteLine("\n------------------------------------------");
        Console.WriteLine("  1.  Add new customer");
        Console.WriteLine("  2.  Add vehicle to customer");
        Console.WriteLine("  3.  Create repair order");
        Console.WriteLine("  4.  Add line to repair order");
        Console.WriteLine("  5.  Search by VIN");
        Console.WriteLine("  6.  Search by phone number");
        Console.WriteLine("  7.  View repair orders for a vehicle");
        Console.WriteLine("  8.  Mark line in progress");
        Console.WriteLine("  9.  Close a labor line");
        Console.WriteLine("  10. Close a repair order");
        Console.WriteLine("  0.  Exit");
        Console.WriteLine("------------------------------------------");
        Console.Write("Select an option: ");
    }

    // ─── Cancel Helper ───────────────────────────────────────────────────────

    private static string? ReadInput(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input) || input == "back")
        {
            Console.WriteLine("Cancelled. Returning to main menu.");
            return null;
        }

        return input;
    }

    // ─── Option Handlers ─────────────────────────────────────────────────────

    private async Task AddCustomerAsync()
    {
        Console.WriteLine("\n--- Add New Customer --- (type 'back' at any prompt to cancel)");

        string? firstName = ReadInput("First name: ");
        if (firstName == null) return;

        string? lastName = ReadInput("Last name: ");
        if (lastName == null) return;

        string? phone = ReadInput("Phone number: ");
        if (phone == null) return;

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
        Console.WriteLine("\n--- Add Vehicle to Customer --- (type 'back' at any prompt to cancel)");

        string? phone = ReadInput("Customer phone number: ");
        if (phone == null) return;

        var customer = await _customerService.FindByPhoneAsync(phone);
        if (customer == null)
        {
            Console.WriteLine("No customer found with that phone number.");
            return;
        }

        Console.WriteLine($"Customer found: {customer.FullName}");

        string? vin = ReadInput("VIN: ");
        if (vin == null) return;

        string? yearInput = ReadInput("Year: ");
        if (yearInput == null) return;

        string? make = ReadInput("Make: ");
        if (make == null) return;

        string? model = ReadInput("Model: ");
        if (model == null) return;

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
        Console.WriteLine("\n--- Create Repair Order --- (type 'back' at any prompt to cancel)");

        string? vin = ReadInput("VIN: ");
        if (vin == null) return;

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
        Console.WriteLine("\n--- Add Line to Repair Order --- (type 'back' at any prompt to cancel)");

        string? roNumber = ReadInput("RO Number: ");
        if (roNumber == null) return;

        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
        {
            Console.WriteLine("No repair order found with that number.");
            return;
        }

        Console.WriteLine($"RO found: {ro.RONumber} | Vehicle: {ro.Vehicle.Description}");
        Console.WriteLine($"Existing lines: {ro.Lines.Count}");

        string? concern = ReadInput("Concern: ");
        if (concern == null) return;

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
        Console.WriteLine("\n--- Search by VIN --- (type 'back' to cancel)");

        string? vin = ReadInput("Enter VIN: ");
        if (vin == null) return;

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
        Console.WriteLine("\n--- Search by Phone Number --- (type 'back' to cancel)");

        string? phone = ReadInput("Enter phone number: ");
        if (phone == null) return;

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
        Console.WriteLine("\n--- View Repair Orders for Vehicle --- (type 'back' to cancel)");

        string? vin = ReadInput("Enter VIN: ");
        if (vin == null) return;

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

    private async Task MarkLineInProgressAsync()
    {
        Console.WriteLine("\n--- Mark Line In Progress --- (type 'back' at any prompt to cancel)");

        string? roNumber = ReadInput("RO Number: ");
        if (roNumber == null) return;

        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
        {
            Console.WriteLine("No repair order found with that number.");
            return;
        }

        Console.WriteLine($"\nRO: {ro.RONumber} | Vehicle: {ro.Vehicle.Description}");
        foreach (var line in ro.Lines.OrderBy(l => l.LineNumber))
        {
            Console.WriteLine($"  Line {line.LineNumber}: {line.Concern} [{line.Status}]");
        }

        string? lineInput = ReadInput("\nEnter line number to mark in progress: ");
        if (lineInput == null) return;

        if (!int.TryParse(lineInput, out int lineNumber))
        {
            Console.WriteLine("Invalid line number.");
            return;
        }

        try
        {
            await _repairOrderService.MarkLineInProgressAsync(ro.Id, lineNumber);
            Console.WriteLine($"\nLine {lineNumber} marked as In Progress.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private async Task CloseLineAsync()
    {
        Console.WriteLine("\n--- Close a Labor Line --- (type 'back' at any prompt to cancel)");

        string? roNumber = ReadInput("RO Number: ");
        if (roNumber == null) return;

        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
        {
            Console.WriteLine("No repair order found with that number.");
            return;
        }

        Console.WriteLine($"\nRO: {ro.RONumber} | Vehicle: {ro.Vehicle.Description}");
        foreach (var line in ro.Lines.OrderBy(l => l.LineNumber))
        {
            Console.WriteLine($"  Line {line.LineNumber}: {line.Concern} [{line.Status}]");
        }

        string? lineInput = ReadInput("\nEnter line number to close: ");
        if (lineInput == null) return;

        if (!int.TryParse(lineInput, out int lineNumber))
        {
            Console.WriteLine("Invalid line number.");
            return;
        }

        try
        {
            await _repairOrderService.CloseLineAsync(ro.Id, lineNumber);
            Console.WriteLine($"\nLine {lineNumber} closed successfully.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private async Task CloseRepairOrderAsync()
    {
        Console.WriteLine("\n--- Close Repair Order --- (type 'back' at any prompt to cancel)");

        string? roNumber = ReadInput("RO Number: ");
        if (roNumber == null) return;

        var ro = await _repairOrderService.GetRepairOrderByNumberAsync(roNumber);
        if (ro == null)
        {
            Console.WriteLine("No repair order found with that number.");
            return;
        }

        Console.WriteLine($"\nRO: {ro.RONumber} | Vehicle: {ro.Vehicle.Description}");
        Console.WriteLine($"Status: {ro.Status}");
        Console.WriteLine("Lines:");
        foreach (var line in ro.Lines.OrderBy(l => l.LineNumber))
        {
            Console.WriteLine($"  Line {line.LineNumber}: {line.Concern} [{line.Status}]");
        }

        string? confirm = ReadInput("\nAre you sure you want to close this RO? (y/n): ");
        if (confirm == null) return;

        if (confirm.ToLower() != "y")
        {
            Console.WriteLine("Cancelled.");
            return;
        }

        try
        {
            await _repairOrderService.CloseRepairOrderAsync(roNumber);
            Console.WriteLine($"\nRepair order {roNumber} closed successfully.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }
}