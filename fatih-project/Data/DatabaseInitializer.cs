using Microsoft.Data.SqlClient;
using fatih_project.Services;

namespace fatih_project.Data;

public static class DatabaseInitializer
{
    private const string MasterConn =
        @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=true;TrustServerCertificate=true;";

    public static void Initialize()
    {
        try
        {
            CreateDatabase();
            using var conn = DatabaseHelper.OpenConnection();
            CreateTables(conn);
            CreateStoredProcedures(conn);
            CreateTriggers(conn);
            SeedData(conn);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Veritabanı başlatılamadı:\n{ex.Message}",
                "DB Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            throw;
        }
    }

    private static void CreateDatabase()
    {
        using var conn = new SqlConnection(MasterConn);
        conn.Open();
        Execute(conn, @"
            IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EVChargingDB')
                CREATE DATABASE EVChargingDB;");
    }

    private static void CreateTables(SqlConnection conn)
    {
        Execute(conn, @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
            CREATE TABLE Users (
                UserID INT PRIMARY KEY IDENTITY(1,1),
                Name NVARCHAR(100) NOT NULL,
                Email NVARCHAR(150) NOT NULL UNIQUE,
                PasswordHash NVARCHAR(256) NOT NULL,
                PhoneNumber NVARCHAR(20),
                Role NVARCHAR(10) NOT NULL DEFAULT 'user'
                    CHECK (Role IN ('user','admin'))
            );");

        Execute(conn, @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Vehicles' AND xtype='U')
            CREATE TABLE Vehicles (
                VehicleID INT PRIMARY KEY IDENTITY(1,1),
                UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
                Brand NVARCHAR(50) NOT NULL,
                Model NVARCHAR(50) NOT NULL,
                BatteryCapacity DECIMAL(5,2) NOT NULL
            );");

        Execute(conn, @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Stations' AND xtype='U')
            CREATE TABLE Stations (
                StationID INT PRIMARY KEY IDENTITY(1,1),
                StationName NVARCHAR(100) NOT NULL,
                Location NVARCHAR(200) NOT NULL,
                ChargerType NVARCHAR(50) NOT NULL,
                TotalSlots INT NOT NULL DEFAULT 1,
                AvailableSlots INT NOT NULL DEFAULT 1,
                PricePerKWh DECIMAL(6,2) NOT NULL,
                CONSTRAINT chk_AvailableSlots CHECK (AvailableSlots >= 0 AND AvailableSlots <= TotalSlots)
            );");

        Execute(conn, @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reservations' AND xtype='U')
            CREATE TABLE Reservations (
                ReservationID INT PRIMARY KEY IDENTITY(1,1),
                UserID INT NOT NULL REFERENCES Users(UserID),
                StationID INT NOT NULL REFERENCES Stations(StationID),
                ReservationDate DATETIME NOT NULL,
                Status NVARCHAR(20) NOT NULL DEFAULT 'pending'
                    CHECK (Status IN ('pending','active','cancelled','completed'))
            );");

        Execute(conn, @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChargingSessions' AND xtype='U')
            CREATE TABLE ChargingSessions (
                SessionID INT PRIMARY KEY IDENTITY(1,1),
                UserID INT NOT NULL REFERENCES Users(UserID),
                StationID INT NOT NULL REFERENCES Stations(StationID),
                StartTime DATETIME NOT NULL,
                EndTime DATETIME,
                EnergyConsumed DECIMAL(8,2) DEFAULT 0,
                TotalCost DECIMAL(10,2) DEFAULT 0
            );");

        Execute(conn, @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Payments' AND xtype='U')
            CREATE TABLE Payments (
                PaymentID INT PRIMARY KEY IDENTITY(1,1),
                SessionID INT NOT NULL REFERENCES ChargingSessions(SessionID),
                Amount DECIMAL(10,2) NOT NULL,
                PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
                PaymentMethod NVARCHAR(50) NOT NULL
            );");
    }

    private static void CreateStoredProcedures(SqlConnection conn)
    {
        Execute(conn, @"
            CREATE OR ALTER PROCEDURE sp_CreateReservation
                @UserID INT, @StationID INT, @ReservationDate DATETIME
            AS BEGIN
                SET NOCOUNT ON;
                BEGIN TRANSACTION;
                BEGIN TRY
                    IF (SELECT AvailableSlots FROM Stations WITH (UPDLOCK, ROWLOCK) WHERE StationID = @StationID) <= 0
                        THROW 50001, 'Müsait slot yok.', 1;
                    INSERT INTO Reservations (UserID, StationID, ReservationDate, Status)
                    VALUES (@UserID, @StationID, @ReservationDate, 'pending');
                    SELECT SCOPE_IDENTITY() AS ReservationID;
                    COMMIT;
                END TRY
                BEGIN CATCH ROLLBACK; THROW; END CATCH
            END;");

        Execute(conn, @"
            CREATE OR ALTER PROCEDURE sp_CancelReservation
                @ReservationID INT
            AS BEGIN
                SET NOCOUNT ON;
                UPDATE Reservations SET Status = 'cancelled'
                WHERE ReservationID = @ReservationID;
            END;");

        Execute(conn, @"
            CREATE OR ALTER PROCEDURE sp_GetUserHistory
                @UserID INT
            AS BEGIN
                SET NOCOUNT ON;
                SELECT cs.SessionID, s.StationName, cs.StartTime, cs.EndTime,
                       cs.EnergyConsumed, cs.TotalCost
                FROM ChargingSessions cs
                JOIN Stations s ON cs.StationID = s.StationID
                WHERE cs.UserID = @UserID
                ORDER BY cs.StartTime DESC;
            END;");

        Execute(conn, @"
            CREATE OR ALTER PROCEDURE sp_GetRevenueReport
                @StartDate DATETIME, @EndDate DATETIME
            AS BEGIN
                SET NOCOUNT ON;
                SELECT s.StationName,
                       COUNT(p.PaymentID) AS TotalPayments,
                       ISNULL(SUM(p.Amount), 0) AS TotalRevenue
                FROM Payments p
                JOIN ChargingSessions cs ON p.SessionID = cs.SessionID
                JOIN Stations s ON cs.StationID = s.StationID
                WHERE p.PaymentDate BETWEEN @StartDate AND @EndDate
                GROUP BY s.StationName
                ORDER BY TotalRevenue DESC;
            END;");

        Execute(conn, @"
            CREATE OR ALTER PROCEDURE sp_GetStationStats
            AS BEGIN
                SET NOCOUNT ON;
                SELECT s.StationName, s.TotalSlots, s.AvailableSlots,
                       s.TotalSlots - s.AvailableSlots AS OccupiedSlots,
                       COUNT(cs.SessionID) AS TotalSessions
                FROM Stations s
                LEFT JOIN ChargingSessions cs ON s.StationID = cs.StationID
                GROUP BY s.StationID, s.StationName, s.TotalSlots, s.AvailableSlots
                ORDER BY TotalSessions DESC;
            END;");
    }

    private static void CreateTriggers(SqlConnection conn)
    {
        Execute(conn, @"
            CREATE OR ALTER TRIGGER trg_AfterReservation
            ON Reservations AFTER INSERT AS BEGIN
                SET NOCOUNT ON;
                UPDATE Stations SET AvailableSlots = AvailableSlots - 1
                FROM Stations s JOIN inserted i ON s.StationID = i.StationID
                WHERE i.Status != 'cancelled';
            END;");

        Execute(conn, @"
            CREATE OR ALTER TRIGGER trg_AfterCancelReservation
            ON Reservations AFTER UPDATE AS BEGIN
                SET NOCOUNT ON;
                IF UPDATE(Status)
                    UPDATE Stations SET AvailableSlots = AvailableSlots + 1
                    FROM Stations s
                    JOIN inserted i ON s.StationID = i.StationID
                    JOIN deleted d ON d.ReservationID = i.ReservationID
                    WHERE i.Status = 'cancelled' AND d.Status != 'cancelled';
            END;");

        Execute(conn, @"
            CREATE OR ALTER TRIGGER trg_AfterPayment
            ON Payments AFTER INSERT AS BEGIN
                SET NOCOUNT ON;
                UPDATE ChargingSessions SET TotalCost = TotalCost + i.Amount
                FROM ChargingSessions cs JOIN inserted i ON cs.SessionID = i.SessionID;
            END;");
    }

    private static void SeedData(SqlConnection conn)
    {
        using var cmdAdmin = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@ev.com')
                INSERT INTO Users (Name, Email, PasswordHash, PhoneNumber, Role)
                VALUES (@Name, @Email, @Hash, @Phone, 'admin');", conn);
        cmdAdmin.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = "Admin";
        cmdAdmin.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 150).Value = "admin@ev.com";
        cmdAdmin.Parameters.Add("@Hash", System.Data.SqlDbType.NVarChar, 256).Value = AuthService.Hash("admin123");
        cmdAdmin.Parameters.Add("@Phone", System.Data.SqlDbType.NVarChar, 20).Value = "05001234567";
        cmdAdmin.ExecuteNonQuery();

        Execute(conn, @"
            IF NOT EXISTS (SELECT 1 FROM Stations)
            BEGIN
                INSERT INTO Stations (StationName, Location, ChargerType, TotalSlots, AvailableSlots, PricePerKWh)
                VALUES
                ('Kadıköy Şarj İstasyonu', 'Kadıköy, İstanbul', 'AC Type 2', 4, 4, 3.50),
                ('Beşiktaş Hızlı Şarj', 'Beşiktaş, İstanbul', 'DC Fast Charge', 2, 2, 5.20),
                ('Ankara AVM Şarj', 'Çankaya, Ankara', 'AC Type 2', 6, 6, 3.10),
                ('İzmir Marina Şarj', 'Konak, İzmir', 'DC Fast Charge', 3, 3, 4.80),
                ('Bursa Sanayi Şarj', 'Nilüfer, Bursa', 'AC Type 1', 5, 5, 2.90);
            END");
    }

    private static void Execute(SqlConnection conn, string sql)
    {
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
