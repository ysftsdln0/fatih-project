using fatih_project.Models;
using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public class ReservationRepository
{
    public int Create(int userId, int stationId, DateTime date)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("sp_CreateReservation", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@StationID", stationId);
        cmd.Parameters.AddWithValue("@ReservationDate", date);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Cancel(int reservationId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("sp_CancelReservation", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@ReservationID", reservationId);
        cmd.ExecuteNonQuery();
    }

    public List<Reservation> GetByUser(int userId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(@"
            SELECT r.ReservationID, r.UserID, r.StationID, s.StationName,
                   r.ReservationDate, r.Status
            FROM Reservations r
            JOIN Stations s ON r.StationID = s.StationID
            WHERE r.UserID = @UID
            ORDER BY r.ReservationDate DESC", conn);
        cmd.Parameters.AddWithValue("@UID", userId);
        using var r = cmd.ExecuteReader();
        var list = new List<Reservation>();
        while (r.Read())
            list.Add(new Reservation
            {
                ReservationID = r.GetInt32(0), UserID = r.GetInt32(1),
                StationID = r.GetInt32(2), StationName = r.GetString(3),
                ReservationDate = r.GetDateTime(4), Status = r.GetString(5)
            });
        return list;
    }
}
