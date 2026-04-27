using fatih_project.Models;
using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public class ChargingSessionRepository
{
    public List<ChargingSession> GetUserHistory(int userId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("sp_GetUserHistory", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@UserID", userId);
        using var r = cmd.ExecuteReader();
        var list = new List<ChargingSession>();
        while (r.Read())
            list.Add(new ChargingSession
            {
                SessionID = r.GetInt32(0), StationName = r.GetString(1),
                StartTime = r.GetDateTime(2),
                EndTime = r.IsDBNull(3) ? null : r.GetDateTime(3),
                EnergyConsumed = r.IsDBNull(4) ? 0 : r.GetDecimal(4),
                TotalCost = r.IsDBNull(5) ? 0 : r.GetDecimal(5)
            });
        return list;
    }

    public int StartSession(int userId, int stationId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "INSERT INTO ChargingSessions (UserID, StationID, StartTime) OUTPUT INSERTED.SessionID VALUES (@UID, @SID, @Start)",
            conn);
        cmd.Parameters.AddWithValue("@UID", userId);
        cmd.Parameters.AddWithValue("@SID", stationId);
        cmd.Parameters.AddWithValue("@Start", DateTime.Now);
        return (int)cmd.ExecuteScalar()!;
    }

    public void EndSession(int sessionId, decimal energyConsumed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "UPDATE ChargingSessions SET EndTime=@End, EnergyConsumed=@Energy WHERE SessionID=@SID",
            conn);
        cmd.Parameters.AddWithValue("@End", DateTime.Now);
        cmd.Parameters.AddWithValue("@Energy", energyConsumed);
        cmd.Parameters.AddWithValue("@SID", sessionId);
        cmd.ExecuteNonQuery();
    }
}
