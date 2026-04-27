namespace fatih_project.Models;

public class Station
{
    public int StationID { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ChargerType { get; set; } = string.Empty;
    public int TotalSlots { get; set; }
    public int AvailableSlots { get; set; }
    public decimal PricePerKWh { get; set; }
}
