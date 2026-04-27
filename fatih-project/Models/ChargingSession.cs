namespace fatih_project.Models;

public class ChargingSession
{
    public int SessionID { get; set; }
    public int UserID { get; set; }
    public int StationID { get; set; }
    public string StationName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal EnergyConsumed { get; set; }
    public decimal TotalCost { get; set; }
}
