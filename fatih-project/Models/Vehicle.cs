namespace fatih_project.Models;

public class Vehicle
{
    public int VehicleID { get; set; }
    public int UserID { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal BatteryCapacity { get; set; }
}
