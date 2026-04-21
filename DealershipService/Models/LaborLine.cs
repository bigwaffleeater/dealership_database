namespace DealershipService.Models;

public class LaborLine
{
    public int Id { get; set; }
    public int LineNumber { get; set; }
    public string Concern { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";

    public int RepairOrderId { get; set; }
    public RepairOrder RepairOrder { get; set; } = null!;
}