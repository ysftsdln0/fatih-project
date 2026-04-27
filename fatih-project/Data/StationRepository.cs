using fatih_project.Models;
using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public class StationRepository
{
    private const string SelectAll =
        "SELECT StationID, StationName, Location, ChargerType, TotalSlots, AvailableSlots, PricePerKWh FROM Stations";

    public List<Station> GetAll()
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(SelectAll + " ORDER BY StationName", conn);
        using var r = cmd.ExecuteReader();
        var list = new List<Station>();
        while (r.Read()) list.Add(Map(r));
        return list;
    }

    public List<Station> GetAvailable()
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(SelectAll + " WHERE AvailableSlots > 0 ORDER BY StationName", conn);
        using var r = cmd.ExecuteReader();
        var list = new List<Station>();
        while (r.Read()) list.Add(Map(r));
        return list;
    }

    public List<Station> GetByChargerType(string type)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(SelectAll + " WHERE ChargerType = @Type ORDER BY StationName", conn);
        cmd.Parameters.Add("@Type", System.Data.SqlDbType.NVarChar, 50).Value = type;
        using var r = cmd.ExecuteReader();
        var list = new List<Station>();
        while (r.Read()) list.Add(Map(r));
        return list;
    }

    public void Insert(Station s)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "INSERT INTO Stations (StationName, Location, ChargerType, TotalSlots, AvailableSlots, PricePerKWh) VALUES (@Name, @Loc, @Type, @Total, @Total, @Price)",
            conn);
        cmd.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = s.StationName;
        cmd.Parameters.Add("@Loc", System.Data.SqlDbType.NVarChar, 200).Value = s.Location;
        cmd.Parameters.Add("@Type", System.Data.SqlDbType.NVarChar, 50).Value = s.ChargerType;
        cmd.Parameters.AddWithValue("@Total", s.TotalSlots);
        cmd.Parameters.AddWithValue("@Price", s.PricePerKWh);
        cmd.ExecuteNonQuery();
    }

    public void Update(Station s)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "UPDATE Stations SET StationName=@Name, Location=@Loc, ChargerType=@Type, TotalSlots=@Total, AvailableSlots = CASE WHEN AvailableSlots > @Total THEN @Total ELSE AvailableSlots END, PricePerKWh=@Price WHERE StationID=@SID",
            conn);
        cmd.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = s.StationName;
        cmd.Parameters.Add("@Loc", System.Data.SqlDbType.NVarChar, 200).Value = s.Location;
        cmd.Parameters.Add("@Type", System.Data.SqlDbType.NVarChar, 50).Value = s.ChargerType;
        cmd.Parameters.AddWithValue("@Total", s.TotalSlots);
        cmd.Parameters.AddWithValue("@Price", s.PricePerKWh);
        cmd.Parameters.AddWithValue("@SID", s.StationID);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int stationId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("DELETE FROM Stations WHERE StationID = @SID", conn);
        cmd.Parameters.AddWithValue("@SID", stationId);
        cmd.ExecuteNonQuery();
    }

    private static Station Map(SqlDataReader r) => new()
    {
        StationID = r.GetInt32(0), StationName = r.GetString(1),
        Location = r.GetString(2), ChargerType = r.GetString(3),
        TotalSlots = r.GetInt32(4), AvailableSlots = r.GetInt32(5),
        PricePerKWh = r.GetDecimal(6)
    };
}
