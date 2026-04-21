using DealershipService.Data;
using DealershipService.Services;
using DealershipService.UI;

using var db = new AppDbContext();
await db.Database.EnsureCreatedAsync();

var customerService = new CustomerService(db);
var vehicleService = new VehicleService(db);
var repairOrderService = new RepairOrderService(db);

var menu = new ConsoleMenu(customerService, vehicleService, repairOrderService);
await menu.RunAsync();