using Microsoft.Data.SqlClient;

namespace fatih_project.Data;

public static class DatabaseHelper
{
    public const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=EVChargingDB;Integrated Security=true;TrustServerCertificate=true;";

    public static SqlConnection OpenConnection()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }
}
