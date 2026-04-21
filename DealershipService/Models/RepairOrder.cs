namespace DealershipService.Models;

public class RepairOrder
{
    public int Id { get; set; }
    public string RONumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public ICollection<LaborLine> Lines { get; set; } = new List<LaborLine>();
}