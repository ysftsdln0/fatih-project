using fatih_project.Models;
using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public class UserRepository
{
    public void Insert(User user)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "INSERT INTO Users (Name, Email, PasswordHash, PhoneNumber, Role) VALUES (@Name, @Email, @Hash, @Phone, @Role)",
            conn);
        cmd.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = user.Name;
        cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 150).Value = user.Email;
        cmd.Parameters.Add("@Hash", System.Data.SqlDbType.NVarChar, 256).Value = user.PasswordHash;
        cmd.Parameters.Add("@Phone", System.Data.SqlDbType.NVarChar, 20).Value = user.PhoneNumber;
        cmd.Parameters.Add("@Role", System.Data.SqlDbType.NVarChar, 10).Value = user.Role;
        cmd.ExecuteNonQuery();
    }

    public User? FindByEmail(string email)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "SELECT UserID, Name, Email, PasswordHash, PhoneNumber, Role FROM Users WHERE Email = @Email",
            conn);
        cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 150).Value = email;
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public bool EmailExists(string email)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Email = @Email", conn);
        cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 150).Value = email;
        return (int)cmd.ExecuteScalar()! > 0;
    }

    public List<User> GetAll()
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "SELECT UserID, Name, Email, PasswordHash, PhoneNumber, Role FROM Users ORDER BY Name",
            conn);
        using var r = cmd.ExecuteReader();
        var list = new List<User>();
        while (r.Read()) list.Add(Map(r));
        return list;
    }

    private static User Map(SqlDataReader r) => new()
    {
        UserID = r.GetInt32(0),
        Name = r.GetString(1),
        Email = r.GetString(2),
        PasswordHash = r.GetString(3),
        PhoneNumber = r.IsDBNull(4) ? "" : r.GetString(4),
        Role = r.GetString(5)
    };
}
