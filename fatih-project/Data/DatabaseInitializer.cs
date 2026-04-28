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
        // Admin
        using var cmdAdmin = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@ev.com')
                INSERT INTO Users (Name, Email, PasswordHash, PhoneNumber, Role)
                VALUES (@Name, @Email, @Hash, @Phone, 'admin');", conn);
        cmdAdmin.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = "Admin";
        cmdAdmin.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 150).Value = "admin@ev.com";
        cmdAdmin.Parameters.Add("@Hash", System.Data.SqlDbType.NVarChar, 256).Value = AuthService.Hash("admin123");
        cmdAdmin.Parameters.Add("@Phone", System.Data.SqlDbType.NVarChar, 20).Value = "05001234567";
        cmdAdmin.ExecuteNonQuery();

        // Demo kullanıcılar
        SeedUser(conn, "Ahmet Yılmaz", "ahmet@demo.com", "ahmet123", "05321112233");
        SeedUser(conn, "Zeynep Kaya", "zeynep@demo.com", "zeynep123", "05334445566");
        SeedUser(conn, "Mehmet Demir", "mehmet@demo.com", "mehmet123", "05387778899");

        // İstasyonlar (tam kapasite — rezervasyonlar trigger'ı düzgün çalıştırır)
        Execute(conn, @"
            IF NOT EXISTS (SELECT 1 FROM Stations)
            BEGIN
                INSERT INTO Stations (StationName, Location, ChargerType, TotalSlots, AvailableSlots, PricePerKWh)
                VALUES
                ('Kadıköy Şarj İstasyonu', 'Kadıköy, İstanbul',  'AC Type 2',      4, 4, 3.50),
                ('Beşiktaş Hızlı Şarj',   'Beşiktaş, İstanbul', 'DC Fast Charge',  2, 2, 5.20),
                ('Ankara AVM Şarj',        'Çankaya, Ankara',    'AC Type 2',       6, 6, 3.10),
                ('İzmir Marina Şarj',      'Konak, İzmir',       'DC Fast Charge',  3, 3, 4.80),
                ('Bursa Sanayi Şarj',      'Nilüfer, Bursa',     'AC Type 1',       5, 5, 2.90);
            END");

        // Araçlar
        Execute(conn, @"
            IF NOT EXISTS (SELECT 1 FROM Vehicles)
            BEGIN
                INSERT INTO Vehicles (UserID, Brand, Model, BatteryCapacity) VALUES
                (2, 'Tesla',      'Model 3', 75.00),
                (2, 'BMW',        'iX3',     74.00),
                (3, 'Togg',       'T10X',    88.50),
                (4, 'Volkswagen', 'ID.4',    82.00);
            END");

        // Rezervasyonlar — tekli insert (trigger her seferinde tek satır görür, düzgün çalışır)
        // Aktif/pending — AvailableSlots düşer
        Execute(conn, @"IF NOT EXISTS (SELECT 1 FROM Reservations)
            INSERT INTO Reservations (UserID, StationID, ReservationDate, Status)
            VALUES (2, 3, DATEADD(day, 1, GETDATE()), 'active');");
        Execute(conn, @"IF (SELECT COUNT(*) FROM Reservations) < 2
            INSERT INTO Reservations (UserID, StationID, ReservationDate, Status)
            VALUES (3, 5, DATEADD(day, 2, GETDATE()), 'pending');");
        // İptal — trigger tetiklenir, sonra cancel trigger slot'u geri verir
        Execute(conn, @"IF (SELECT COUNT(*) FROM Reservations) < 3
            INSERT INTO Reservations (UserID, StationID, ReservationDate, Status)
            VALUES (4, 2, DATEADD(day,-1, GETDATE()), 'pending');");
        Execute(conn, @"IF (SELECT COUNT(*) FROM Reservations) = 3
            UPDATE Reservations SET Status='cancelled'
            WHERE ReservationID = (SELECT MAX(ReservationID) FROM Reservations);");

        // Şarj oturumları (doğrudan insert — trigger yok)
        Execute(conn, @"
            IF NOT EXISTS (SELECT 1 FROM ChargingSessions)
            BEGIN
                INSERT INTO ChargingSessions (UserID, StationID, StartTime, EndTime, EnergyConsumed, TotalCost) VALUES
                (2, 1, DATEADD(day,-10, GETDATE()), DATEADD(hour,2, DATEADD(day,-10,GETDATE())), 32.50, 113.75),
                (2, 2, DATEADD(day,-7,  GETDATE()), DATEADD(hour,1, DATEADD(day,-7, GETDATE())), 45.20, 235.04),
                (3, 3, DATEADD(day,-5,  GETDATE()), DATEADD(hour,3, DATEADD(day,-5, GETDATE())), 28.80,  89.28),
                (4, 4, DATEADD(day,-3,  GETDATE()), DATEADD(hour,2, DATEADD(day,-3, GETDATE())), 38.60, 185.28),
                (3, 1, DATEADD(day,-1,  GETDATE()), DATEADD(hour,1, DATEADD(day,-1, GETDATE())), 21.40,  74.90);
            END");

        // Ödemeler (trigger TotalCost'u günceller)
        Execute(conn, @"
            IF NOT EXISTS (SELECT 1 FROM Payments)
            BEGIN
                INSERT INTO Payments (SessionID, Amount, PaymentDate, PaymentMethod) VALUES
                (1, 113.75, DATEADD(day,-10, GETDATE()), 'Kredi Kartı'),
                (2, 235.04, DATEADD(day,-7,  GETDATE()), 'Kredi Kartı'),
                (3,  89.28, DATEADD(day,-5,  GETDATE()), 'Banka Kartı'),
                (4, 185.28, DATEADD(day,-3,  GETDATE()), 'Kredi Kartı'),
                (5,  74.90, DATEADD(day,-1,  GETDATE()), 'Banka Kartı');
            END");
    }

    private static void SeedUser(SqlConnection conn, string name, string email, string password, string phone)
    {
        using var cmd = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
                INSERT INTO Users (Name, Email, PasswordHash, PhoneNumber, Role)
                VALUES (@Name, @Email, @Hash, @Phone, 'user');", conn);
        cmd.Parameters.Add("@Name",  System.Data.SqlDbType.NVarChar, 100).Value = name;
        cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 150).Value = email;
        cmd.Parameters.Add("@Hash",  System.Data.SqlDbType.NVarChar, 256).Value = AuthService.Hash(password);
        cmd.Parameters.Add("@Phone", System.Data.SqlDbType.NVarChar, 20).Value  = phone;
        cmd.ExecuteNonQuery();
    }

    private static void Execute(SqlConnection conn, string sql)
    {
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
