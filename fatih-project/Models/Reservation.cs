namespace fatih_project.Models;

public class Reservation
{
    public int ReservationID { get; set; }
    public int UserID { get; set; }
    public int StationID { get; set; }
    public string StationName { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public string Status { get; set; } = "pending";
}
