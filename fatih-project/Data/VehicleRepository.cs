using fatih_project.Models;
using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public class VehicleRepository
{
    public void Insert(Vehicle v)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "INSERT INTO Vehicles (UserID, Brand, Model, BatteryCapacity) VALUES (@UID, @Brand, @Model, @Cap)",
            conn);
        cmd.Parameters.AddWithValue("@UID", v.UserID);
        cmd.Parameters.Add("@Brand", System.Data.SqlDbType.NVarChar, 50).Value = v.Brand;
        cmd.Parameters.Add("@Model", System.Data.SqlDbType.NVarChar, 50).Value = v.Model;
        cmd.Parameters.AddWithValue("@Cap", v.BatteryCapacity);
        cmd.ExecuteNonQuery();
    }

    public List<Vehicle> GetByUser(int userId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "SELECT VehicleID, UserID, Brand, Model, BatteryCapacity FROM Vehicles WHERE UserID = @UID",
            conn);
        cmd.Parameters.AddWithValue("@UID", userId);
        using var r = cmd.ExecuteReader();
        var list = new List<Vehicle>();
        while (r.Read())
            list.Add(new Vehicle
            {
                VehicleID = r.GetInt32(0), UserID = r.GetInt32(1),
                Brand = r.GetString(2), Model = r.GetString(3),
                BatteryCapacity = r.GetDecimal(4)
            });
        return list;
    }

    public void Delete(int vehicleId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("DELETE FROM Vehicles WHERE VehicleID = @VID", conn);
        cmd.Parameters.AddWithValue("@VID", vehicleId);
        cmd.ExecuteNonQuery();
    }
}
