using fatih_project.Models;
using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public class PaymentRepository
{
    public void Insert(Payment p)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "INSERT INTO Payments (SessionID, Amount, PaymentDate, PaymentMethod) VALUES (@SID, @Amount, @Date, @Method)",
            conn);
        cmd.Parameters.AddWithValue("@SID", p.SessionID);
        cmd.Parameters.AddWithValue("@Amount", p.Amount);
        cmd.Parameters.AddWithValue("@Date", p.PaymentDate);
        cmd.Parameters.Add("@Method", System.Data.SqlDbType.NVarChar, 50).Value = p.PaymentMethod;
        cmd.ExecuteNonQuery();
    }

    public List<Payment> GetByUser(int userId)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(@"
            SELECT p.PaymentID, p.SessionID, p.Amount, p.PaymentDate, p.PaymentMethod
            FROM Payments p
            JOIN ChargingSessions cs ON p.SessionID = cs.SessionID
            WHERE cs.UserID = @UID
            ORDER BY p.PaymentDate DESC", conn);
        cmd.Parameters.AddWithValue("@UID", userId);
        using var r = cmd.ExecuteReader();
        var list = new List<Payment>();
        while (r.Read())
            list.Add(new Payment
            {
                PaymentID = r.GetInt32(0), SessionID = r.GetInt32(1),
                Amount = r.GetDecimal(2), PaymentDate = r.GetDateTime(3),
                PaymentMethod = r.GetString(4)
            });
        return list;
    }

    public List<(string StationName, int TotalPayments, decimal TotalRevenue)> GetRevenueReport(
        DateTime startDate, DateTime endDate)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("sp_GetRevenueReport", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@StartDate", startDate);
        cmd.Parameters.AddWithValue("@EndDate", endDate);
        using var r = cmd.ExecuteReader();
        var list = new List<(string, int, decimal)>();
        while (r.Read())
            list.Add((r.GetString(0), r.GetInt32(1), r.GetDecimal(2)));
        return list;
    }

    public System.Data.DataTable GetStationStats()
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("sp_GetStationStats", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        using var r = cmd.ExecuteReader();
        var table = new System.Data.DataTable();
        table.Load(r);
        return table;
    }
}
