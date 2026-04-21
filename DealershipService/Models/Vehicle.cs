namespace DealershipService.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string VIN { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();

    public string Description => $"{Year} {Make} {Model} ({VIN})";
}