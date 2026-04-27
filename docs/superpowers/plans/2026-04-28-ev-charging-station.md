# EV Charging Station Management System — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Mevcut araç değerleme projesini sıfırdan EV Şarj İstasyonu Yönetim Sistemine dönüştür.

**Architecture:** Windows Forms TabControl (LoginForm → MainForm kullanıcı / AdminForm admin). Forms → Services → Repositories → ADO.NET → SQL Server LocalDB katman sırası. Hiçbir form doğrudan SQL çalıştırmaz.

**Tech Stack:** C# .NET 8, Windows Forms, ADO.NET, Microsoft.Data.SqlClient 5.2.0, SQL Server LocalDB, SHA-256 password hashing.

---

### Task 1: Cleanup & Project Setup

**Files:**
- Modify: `fatih-project/fatih-project.csproj`
- Delete: `fatih-project/Form1.cs`, `fatih-project/Form1.Designer.cs`, `fatih-project/Form1.resx`
- Delete: `fatih-project/RecordsPopupForm.cs`
- Delete: `fatih-project/Models/CarValuationInput.cs`, `fatih-project/Models/CarValuationRecord.cs`
- Delete: `fatih-project/Models/PriceCalculationResult.cs`, `fatih-project/Models/PriceImpact.cs`
- Delete: `fatih-project/Data/CarValuationRepository.cs`
- Delete: `fatih-project/Services/PricingService.cs`
- Create dirs: `fatih-project/Forms/`, `fatih-project/SQL/`

- [ ] **Step 1: Delete eski dosyalar**

Sil: `Form1.cs`, `Form1.Designer.cs`, `Form1.resx`, `RecordsPopupForm.cs`, `Models/CarValuationInput.cs`, `Models/CarValuationRecord.cs`, `Models/PriceCalculationResult.cs`, `Models/PriceImpact.cs`, `Data/CarValuationRepository.cs`, `Services/PricingService.cs`

- [ ] **Step 2: fatih-project.csproj güncelle**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <RootNamespace>fatih_project</RootNamespace>
    <Nullable>enable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Data.SqlClient" Version="5.2.0" />
  </ItemGroup>
</Project>
```

- [ ] **Step 3: Klasör oluştur**

`Forms/` ve `SQL/` klasörlerini oluştur.

- [ ] **Step 4: Build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED (0 hata)

---

### Task 2: Database Initializer & SQL Scripts

**Files:**
- Create: `fatih-project/Data/DatabaseInitializer.cs`
- Create: `fatih-project/SQL/CreateTables.sql` (referans için)
- Create: `fatih-project/SQL/StoredProcedures.sql` (referans için)
- Create: `fatih-project/SQL/Triggers.sql` (referans için)

- [ ] **Step 1: DatabaseInitializer.cs yaz**

```csharp
using Microsoft.Data.SqlClient;
using fatih_project.Services;

namespace fatih_project.Data;

public static class DatabaseInitializer
{
    private const string MasterConn =
        @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=true;TrustServerCertificate=true;";

    public static void Initialize()
    {
        CreateDatabase();
        using var conn = DatabaseHelper.OpenConnection();
        CreateTables(conn);
        CreateStoredProcedures(conn);
        CreateTriggers(conn);
        SeedData(conn);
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
                PricePerKWh DECIMAL(6,2) NOT NULL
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
                    IF (SELECT AvailableSlots FROM Stations WHERE StationID = @StationID) <= 0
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
        // Admin kullanıcı
        using var cmdAdmin = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@ev.com')
                INSERT INTO Users (Name, Email, PasswordHash, PhoneNumber, Role)
                VALUES (@Name, @Email, @Hash, @Phone, 'admin');", conn);
        cmdAdmin.Parameters.AddWithValue("@Name", "Admin");
        cmdAdmin.Parameters.AddWithValue("@Email", "admin@ev.com");
        cmdAdmin.Parameters.AddWithValue("@Hash", AuthService.Hash("admin123"));
        cmdAdmin.Parameters.AddWithValue("@Phone", "05001234567");
        cmdAdmin.ExecuteNonQuery();

        // Örnek istasyonlar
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
```

- [ ] **Step 2: SQL referans dosyaları yaz (opsiyonel, dokümantasyon)**

`SQL/CreateTables.sql`, `SQL/StoredProcedures.sql`, `SQL/Triggers.sql` — DatabaseInitializer.cs içindeki SQL metinlerini buraya kopyala. Hocaya göstermek için.

---

### Task 3: Models

**Files:**
- Create: `fatih-project/Models/User.cs`
- Create: `fatih-project/Models/Vehicle.cs`
- Create: `fatih-project/Models/Station.cs`
- Create: `fatih-project/Models/Reservation.cs`
- Create: `fatih-project/Models/ChargingSession.cs`
- Create: `fatih-project/Models/Payment.cs`

- [ ] **Step 1: User.cs**

```csharp
namespace fatih_project.Models;

public class User
{
    public int UserID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = "user";
}
```

- [ ] **Step 2: Vehicle.cs**

```csharp
namespace fatih_project.Models;

public class Vehicle
{
    public int VehicleID { get; set; }
    public int UserID { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal BatteryCapacity { get; set; }
}
```

- [ ] **Step 3: Station.cs**

```csharp
namespace fatih_project.Models;

public class Station
{
    public int StationID { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ChargerType { get; set; } = string.Empty;
    public int TotalSlots { get; set; }
    public int AvailableSlots { get; set; }
    public decimal PricePerKWh { get; set; }
}
```

- [ ] **Step 4: Reservation.cs**

```csharp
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
```

- [ ] **Step 5: ChargingSession.cs**

```csharp
namespace fatih_project.Models;

public class ChargingSession
{
    public int SessionID { get; set; }
    public int UserID { get; set; }
    public int StationID { get; set; }
    public string StationName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal EnergyConsumed { get; set; }
    public decimal TotalCost { get; set; }
}
```

- [ ] **Step 6: Payment.cs**

```csharp
namespace fatih_project.Models;

public class Payment
{
    public int PaymentID { get; set; }
    public int SessionID { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}
```

- [ ] **Step 7: Build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED

---

### Task 4: Data Layer (DatabaseHelper, Session, Repositories)

**Files:**
- Create: `fatih-project/Data/DatabaseHelper.cs`
- Create: `fatih-project/Session.cs`
- Create: `fatih-project/Data/UserRepository.cs`
- Create: `fatih-project/Data/VehicleRepository.cs`
- Create: `fatih-project/Data/StationRepository.cs`
- Create: `fatih-project/Data/ReservationRepository.cs`
- Create: `fatih-project/Data/ChargingSessionRepository.cs`
- Create: `fatih-project/Data/PaymentRepository.cs`

- [ ] **Step 1: DatabaseHelper.cs**

```csharp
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
```

- [ ] **Step 2: Session.cs**

```csharp
using fatih_project.Models;

namespace fatih_project;

public static class Session
{
    public static User? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.Role == "admin";
    public static bool RestartApp { get; set; }

    public static void Clear()
    {
        CurrentUser = null;
        RestartApp = false;
    }
}
```

- [ ] **Step 3: UserRepository.cs**

```csharp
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
        cmd.Parameters.AddWithValue("@Name", user.Name);
        cmd.Parameters.AddWithValue("@Email", user.Email);
        cmd.Parameters.AddWithValue("@Hash", user.PasswordHash);
        cmd.Parameters.AddWithValue("@Phone", user.PhoneNumber);
        cmd.Parameters.AddWithValue("@Role", user.Role);
        cmd.ExecuteNonQuery();
    }

    public User? FindByEmail(string email)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "SELECT UserID, Name, Email, PasswordHash, PhoneNumber, Role FROM Users WHERE Email = @Email",
            conn);
        cmd.Parameters.AddWithValue("@Email", email);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public bool EmailExists(string email)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Email = @Email", conn);
        cmd.Parameters.AddWithValue("@Email", email);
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
```

- [ ] **Step 4: VehicleRepository.cs**

```csharp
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
        cmd.Parameters.AddWithValue("@Brand", v.Brand);
        cmd.Parameters.AddWithValue("@Model", v.Model);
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
```

- [ ] **Step 5: StationRepository.cs**

```csharp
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
        cmd.Parameters.AddWithValue("@Type", type);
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
        cmd.Parameters.AddWithValue("@Name", s.StationName);
        cmd.Parameters.AddWithValue("@Loc", s.Location);
        cmd.Parameters.AddWithValue("@Type", s.ChargerType);
        cmd.Parameters.AddWithValue("@Total", s.TotalSlots);
        cmd.Parameters.AddWithValue("@Price", s.PricePerKWh);
        cmd.ExecuteNonQuery();
    }

    public void Update(Station s)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var cmd = new SqlCommand(
            "UPDATE Stations SET StationName=@Name, Location=@Loc, ChargerType=@Type, TotalSlots=@Total, PricePerKWh=@Price WHERE StationID=@SID",
            conn);
        cmd.Parameters.AddWithValue("@Name", s.StationName);
        cmd.Parameters.AddWithValue("@Loc", s.Location);
        cmd.Parameters.AddWithValue("@Type", s.ChargerType);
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
```

- [ ] **Step 6: ReservationRepository.cs**

```csharp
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
```

- [ ] **Step 7: ChargingSessionRepository.cs**

```csharp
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
```

- [ ] **Step 8: PaymentRepository.cs**

```csharp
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
        cmd.Parameters.AddWithValue("@Method", p.PaymentMethod);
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
```

- [ ] **Step 9: Build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED

---

### Task 5: Services & Program.cs

**Files:**
- Create: `fatih-project/Services/AuthService.cs`
- Create: `fatih-project/Services/StationService.cs`
- Create: `fatih-project/Services/ReservationService.cs`
- Create: `fatih-project/Services/ReportService.cs`
- Modify: `fatih-project/Program.cs`

- [ ] **Step 1: AuthService.cs**

```csharp
using System.Security.Cryptography;
using System.Text;
using fatih_project.Data;
using fatih_project.Models;

namespace fatih_project.Services;

public class AuthService
{
    private readonly UserRepository _users = new();

    public User? Login(string email, string password)
    {
        var user = _users.FindByEmail(email);
        return user?.PasswordHash == Hash(password) ? user : null;
    }

    public (bool Success, string Error) Register(string name, string email, string password, string phone)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "Tüm alanları doldurun.");
        if (_users.EmailExists(email))
            return (false, "Bu e-posta zaten kayıtlı.");
        _users.Insert(new User
        {
            Name = name, Email = email,
            PasswordHash = Hash(password),
            PhoneNumber = phone, Role = "user"
        });
        return (true, string.Empty);
    }

    public static string Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLower();
    }
}
```

- [ ] **Step 2: StationService.cs**

```csharp
using fatih_project.Data;
using fatih_project.Models;

namespace fatih_project.Services;

public class StationService
{
    private readonly StationRepository _repo = new();

    public List<Station> GetAll() => _repo.GetAll();
    public List<Station> GetAvailable() => _repo.GetAvailable();
    public List<Station> GetByChargerType(string type) => _repo.GetByChargerType(type);
    public void Add(Station s) => _repo.Insert(s);
    public void Update(Station s) => _repo.Update(s);
    public void Delete(int stationId) => _repo.Delete(stationId);
}
```

- [ ] **Step 3: ReservationService.cs**

```csharp
using fatih_project.Data;
using fatih_project.Models;

namespace fatih_project.Services;

public class ReservationService
{
    private readonly ReservationRepository _reservations = new();
    private readonly ChargingSessionRepository _sessions = new();
    private readonly PaymentRepository _payments = new();

    public (bool Success, string Error) CreateReservation(int userId, int stationId, DateTime date)
    {
        try
        {
            _reservations.Create(userId, stationId, date);
            return (true, string.Empty);
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    public void CancelReservation(int reservationId) => _reservations.Cancel(reservationId);

    public List<Reservation> GetUserReservations(int userId) => _reservations.GetByUser(userId);

    public List<ChargingSession> GetUserHistory(int userId) => _sessions.GetUserHistory(userId);

    public int StartSession(int userId, int stationId) => _sessions.StartSession(userId, stationId);

    public void EndSession(int sessionId, decimal energy) => _sessions.EndSession(sessionId, energy);

    public (bool Success, string Error) ProcessPayment(int sessionId, decimal amount, string method)
    {
        try
        {
            _payments.Insert(new Payment
            {
                SessionID = sessionId, Amount = amount,
                PaymentDate = DateTime.Now, PaymentMethod = method
            });
            return (true, string.Empty);
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    public List<Payment> GetUserPayments(int userId) => _payments.GetByUser(userId);
}
```

- [ ] **Step 4: ReportService.cs**

```csharp
using fatih_project.Data;
using System.Data;

namespace fatih_project.Services;

public class ReportService
{
    private readonly PaymentRepository _payments = new();

    public List<(string StationName, int TotalPayments, decimal TotalRevenue)> GetRevenue(
        DateTime start, DateTime end)
        => _payments.GetRevenueReport(start, end);

    public DataTable GetStationStats() => _payments.GetStationStats();
}
```

- [ ] **Step 5: Program.cs**

```csharp
using fatih_project.Data;
using fatih_project.Forms;

namespace fatih_project;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        DatabaseInitializer.Initialize();

        bool run = true;
        while (run)
        {
            Application.Run(new LoginForm());

            if (Session.CurrentUser == null) break;

            if (Session.IsAdmin)
                Application.Run(new AdminForm());
            else
                Application.Run(new MainForm());

            run = Session.RestartApp;
            Session.Clear();
        }
    }
}
```

- [ ] **Step 6: Build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED (Forms henüz yok — CS0246 hatası alınabilir, sonraki task'ta çözülür)

---

### Task 6: LoginForm & RegisterForm

**Files:**
- Create: `fatih-project/Forms/LoginForm.cs`
- Create: `fatih-project/Forms/LoginForm.Designer.cs`
- Create: `fatih-project/Forms/RegisterForm.cs`
- Create: `fatih-project/Forms/RegisterForm.Designer.cs`

- [ ] **Step 1: LoginForm.cs**

```csharp
using fatih_project.Services;

namespace fatih_project.Forms;

public partial class LoginForm : Form
{
    private readonly AuthService _auth = new();

    public LoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        var email = txtEmail.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("E-posta ve şifre girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var user = _auth.Login(email, password);
        if (user == null)
        {
            MessageBox.Show("E-posta veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Session.CurrentUser = user;
        Close();
    }

    private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var form = new RegisterForm();
        form.ShowDialog(this);
    }
}
```

- [ ] **Step 2: LoginForm.Designer.cs**

```csharp
namespace fatih_project.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlCard;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private LinkLabel lnkRegister;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCard = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        lnkRegister = new LinkLabel();
        pnlCard.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.BackColor = Color.White;
        pnlCard.BorderStyle = BorderStyle.FixedSingle;
        pnlCard.Controls.AddRange(new Control[] {
            lblTitle, lblSubtitle, lblEmail, txtEmail,
            lblPassword, txtPassword, btnLogin, lnkRegister });
        pnlCard.Location = new Point(90, 70);
        pnlCard.Size = new Size(400, 380);

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 136, 229);
        lblTitle.Location = new Point(20, 25);
        lblTitle.Size = new Size(360, 35);
        lblTitle.Text = "EV Şarj İstasyonu";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblSubtitle
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(20, 60);
        lblSubtitle.Size = new Size(360, 20);
        lblSubtitle.Text = "Yönetim Sistemi";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblEmail
        lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEmail.Location = new Point(30, 100);
        lblEmail.Size = new Size(340, 18);
        lblEmail.Text = "E-Posta";

        // txtEmail
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(30, 120);
        txtEmail.Size = new Size(340, 26);

        // lblPassword
        lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPassword.Location = new Point(30, 160);
        lblPassword.Size = new Size(340, 18);
        lblPassword.Text = "Şifre";

        // txtPassword
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(30, 180);
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(340, 26);

        // btnLogin
        btnLogin.BackColor = Color.FromArgb(30, 136, 229);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(30, 230);
        btnLogin.Size = new Size(340, 42);
        btnLogin.Text = "Giriş Yap";
        btnLogin.Click += btnLogin_Click;

        // lnkRegister
        lnkRegister.Location = new Point(30, 290);
        lnkRegister.Size = new Size(340, 20);
        lnkRegister.Text = "Hesabın yok mu? Kayıt ol";
        lnkRegister.TextAlign = ContentAlignment.MiddleCenter;
        lnkRegister.LinkClicked += lnkRegister_LinkClicked;

        // LoginForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(240, 244, 248);
        ClientSize = new Size(580, 520);
        Controls.Add(pnlCard);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "EV Şarj İstasyonu Yönetim Sistemi";
        AcceptButton = btnLogin;

        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }
}
```

- [ ] **Step 3: RegisterForm.cs**

```csharp
using fatih_project.Services;

namespace fatih_project.Forms;

public partial class RegisterForm : Form
{
    private readonly AuthService _auth = new();

    public RegisterForm()
    {
        InitializeComponent();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        var (success, error) = _auth.Register(
            txtName.Text.Trim(),
            txtEmail.Text.Trim(),
            txtPassword.Text,
            txtPhone.Text.Trim());

        if (!success)
        {
            MessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.", "Başarılı",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }

    private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Close();
    }
}
```

- [ ] **Step 4: RegisterForm.Designer.cs**

```csharp
namespace fatih_project.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlCard;
    private Label lblTitle;
    private Label lblName;
    private TextBox txtName;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblPhone;
    private TextBox txtPhone;
    private Button btnRegister;
    private LinkLabel lnkLogin;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCard = new Panel();
        lblTitle = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        btnRegister = new Button();
        lnkLogin = new LinkLabel();
        pnlCard.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.BackColor = Color.White;
        pnlCard.BorderStyle = BorderStyle.FixedSingle;
        pnlCard.Controls.AddRange(new Control[] {
            lblTitle, lblName, txtName, lblEmail, txtEmail,
            lblPassword, txtPassword, lblPhone, txtPhone,
            btnRegister, lnkLogin });
        pnlCard.Location = new Point(90, 50);
        pnlCard.Size = new Size(400, 460);

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 136, 229);
        lblTitle.Location = new Point(20, 20);
        lblTitle.Size = new Size(360, 30);
        lblTitle.Text = "Yeni Hesap Oluştur";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        int y = 70;
        void AddField(Label lbl, string text, TextBox txt, ref int top, bool isPwd = false)
        {
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.Location = new Point(30, top);
            lbl.Size = new Size(340, 18);
            lbl.Text = text;
            top += 20;
            txt.Font = new Font("Segoe UI", 10F);
            txt.Location = new Point(30, top);
            txt.Size = new Size(340, 26);
            if (isPwd) txt.PasswordChar = '*';
            top += 40;
        }

        AddField(lblName, "Ad Soyad", txtName, ref y);
        AddField(lblEmail, "E-Posta", txtEmail, ref y);
        AddField(lblPassword, "Şifre", txtPassword, ref y, true);
        AddField(lblPhone, "Telefon", txtPhone, ref y);

        // btnRegister
        btnRegister.BackColor = Color.FromArgb(76, 175, 80);
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRegister.ForeColor = Color.White;
        btnRegister.Location = new Point(30, y);
        btnRegister.Size = new Size(340, 42);
        btnRegister.Text = "Kayıt Ol";
        btnRegister.Click += btnRegister_Click;

        // lnkLogin
        lnkLogin.Location = new Point(30, y + 55);
        lnkLogin.Size = new Size(340, 20);
        lnkLogin.Text = "Zaten hesabın var mı? Giriş yap";
        lnkLogin.TextAlign = ContentAlignment.MiddleCenter;
        lnkLogin.LinkClicked += lnkLogin_LinkClicked;

        // RegisterForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(240, 244, 248);
        ClientSize = new Size(580, 560);
        Controls.Add(pnlCard);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kayıt Ol";
        AcceptButton = btnRegister;

        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }
}
```

- [ ] **Step 5: Build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED (AdminForm ve MainForm henüz yok — hata devam eder, Task 7'de çözülür)

---

### Task 7: MainForm

**Files:**
- Create: `fatih-project/Forms/MainForm.cs`
- Create: `fatih-project/Forms/MainForm.Designer.cs`

- [ ] **Step 1: MainForm.cs**

```csharp
using fatih_project.Models;
using fatih_project.Services;

namespace fatih_project.Forms;

public partial class MainForm : Form
{
    private readonly StationService _stations = new();
    private readonly ReservationService _reservations = new();

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        lblWelcome.Text = $"Hoş geldiniz, {Session.CurrentUser!.Name}!";
        LoadDashboard();
    }

    private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (tabMain.SelectedIndex)
        {
            case 0: LoadDashboard(); break;
            case 1: LoadStations(); break;
            case 2: LoadReservationTab(); break;
            case 3: LoadVehicles(); break;
            case 4: LoadHistory(); break;
            case 5: LoadPayments(); break;
        }
    }

    // ── Dashboard ──────────────────────────────────────────────────────
    private void LoadDashboard()
    {
        var reservations = _reservations.GetUserReservations(Session.CurrentUser!.UserID);
        var active = reservations.Where(r => r.Status is "pending" or "active").ToList();
        dgvDashboard.DataSource = active.Select(r => new
        {
            r.ReservationID, r.StationName,
            Tarih = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
            r.Status
        }).ToList();

        var payments = _reservations.GetUserPayments(Session.CurrentUser.UserID);
        lblTotalSpent.Text = $"Toplam Harcama: {payments.Sum(p => p.Amount):N2} ₺";
    }

    // ── İstasyonlar ────────────────────────────────────────────────────
    private void LoadStations(string? filterType = null)
    {
        var list = filterType == null || filterType == "Tümü"
            ? _stations.GetAll()
            : _stations.GetByChargerType(filterType);

        dgvStations.DataSource = list.Select(s => new
        {
            s.StationID, s.StationName, s.Location, s.ChargerType,
            Müsait = $"{s.AvailableSlots}/{s.TotalSlots}",
            Fiyat = $"{s.PricePerKWh:N2} ₺/kWh"
        }).ToList();
    }

    private void btnFilterStations_Click(object sender, EventArgs e)
    {
        LoadStations(cmbChargerFilter.SelectedItem?.ToString());
    }

    // ── Rezervasyon ────────────────────────────────────────────────────
    private void LoadReservationTab()
    {
        var available = _stations.GetAvailable();
        cmbReservationStation.DataSource = available;
        cmbReservationStation.DisplayMember = "StationName";
        cmbReservationStation.ValueMember = "StationID";
        LoadMyReservations();
    }

    private void LoadMyReservations()
    {
        var list = _reservations.GetUserReservations(Session.CurrentUser!.UserID);
        dgvReservations.DataSource = list.Select(r => new
        {
            r.ReservationID, r.StationName,
            Tarih = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
            r.Status
        }).ToList();
    }

    private void btnReserve_Click(object sender, EventArgs e)
    {
        if (cmbReservationStation.SelectedItem is not Station station)
        {
            MessageBox.Show("İstasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (success, error) = _reservations.CreateReservation(
            Session.CurrentUser!.UserID, station.StationID, dtpReservation.Value);

        if (!success)
        {
            MessageBox.Show($"Rezervasyon başarısız: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Rezervasyon oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadReservationTab();
    }

    private void btnCancelReservation_Click(object sender, EventArgs e)
    {
        if (dgvReservations.CurrentRow?.Cells["ReservationID"].Value is not int resId)
            return;

        var confirm = MessageBox.Show("Rezervasyonu iptal et?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        _reservations.CancelReservation(resId);
        LoadMyReservations();
    }

    // ── Araçlarım ──────────────────────────────────────────────────────
    private void LoadVehicles()
    {
        var vehicleService = new VehicleRepository_Wrapper();
        dgvVehicles.DataSource = vehicleService.GetByUser(Session.CurrentUser!.UserID)
            .Select(v => new { v.VehicleID, v.Brand, v.Model, Batarya = $"{v.BatteryCapacity} kWh" })
            .ToList();
    }

    private void btnAddVehicle_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBrand.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
        {
            MessageBox.Show("Marka ve model girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(txtBattery.Text, out var cap) || cap <= 0)
        {
            MessageBox.Show("Geçerli batarya kapasitesi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var repo = new VehicleRepository_Wrapper();
        repo.Insert(new Vehicle
        {
            UserID = Session.CurrentUser!.UserID,
            Brand = txtBrand.Text.Trim(),
            Model = txtModel.Text.Trim(),
            BatteryCapacity = cap
        });

        txtBrand.Clear(); txtModel.Clear(); txtBattery.Clear();
        LoadVehicles();
    }

    private void btnDeleteVehicle_Click(object sender, EventArgs e)
    {
        if (dgvVehicles.CurrentRow?.Cells["VehicleID"].Value is not int vid) return;
        var repo = new VehicleRepository_Wrapper();
        repo.Delete(vid);
        LoadVehicles();
    }

    // ── Şarj Geçmişi ───────────────────────────────────────────────────
    private void LoadHistory()
    {
        var history = _reservations.GetUserHistory(Session.CurrentUser!.UserID);
        dgvHistory.DataSource = history.Select(h => new
        {
            h.SessionID, h.StationName,
            Başlangıç = h.StartTime.ToString("dd.MM.yyyy HH:mm"),
            Bitiş = h.EndTime?.ToString("dd.MM.yyyy HH:mm") ?? "-",
            Enerji = $"{h.EnergyConsumed:N2} kWh",
            Maliyet = $"{h.TotalCost:N2} ₺"
        }).ToList();

        lblTotalEnergy.Text = $"Toplam Enerji: {history.Sum(h => h.EnergyConsumed):N2} kWh";
        lblTotalCost.Text = $"Toplam Maliyet: {history.Sum(h => h.TotalCost):N2} ₺";
    }

    // ── Ödemeler ───────────────────────────────────────────────────────
    private void LoadPayments()
    {
        var payments = _reservations.GetUserPayments(Session.CurrentUser!.UserID);
        dgvPayments.DataSource = payments.Select(p => new
        {
            p.PaymentID, p.SessionID,
            Tutar = $"{p.Amount:N2} ₺",
            Tarih = p.PaymentDate.ToString("dd.MM.yyyy HH:mm"),
            p.PaymentMethod
        }).ToList();
    }

    private void btnPay_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSessionId.Text, out var sessionId) || sessionId <= 0)
        {
            MessageBox.Show("Geçerli Oturum ID girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(txtAmount.Text, out var amount) || amount <= 0)
        {
            MessageBox.Show("Geçerli tutar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Kredi Kartı";
        var (success, error) = _reservations.ProcessPayment(sessionId, amount, method);

        if (!success)
        {
            MessageBox.Show($"Ödeme başarısız: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Ödeme başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        txtSessionId.Clear(); txtAmount.Clear();
        LoadPayments();
    }

    // ── Logout ─────────────────────────────────────────────────────────
    private void btnLogout_Click(object sender, EventArgs e)
    {
        Session.RestartApp = true;
        Close();
    }
}

// VehicleRepository için inline wrapper (Services katmanı yok çünkü basit CRUD)
file class VehicleRepository_Wrapper : fatih_project.Data.VehicleRepository { }
```

- [ ] **Step 2: MainForm.Designer.cs**

```csharp
namespace fatih_project.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    // Top bar
    private Panel pnlTopBar;
    private Label lblWelcome;
    private Button btnLogout;

    // TabControl
    private TabControl tabMain;
    private TabPage tabDashboard;
    private TabPage tabStations;
    private TabPage tabReservation;
    private TabPage tabVehicles;
    private TabPage tabHistory;
    private TabPage tabPayments;

    // Dashboard controls
    private DataGridView dgvDashboard;
    private Label lblTotalSpent;

    // Stations controls
    private ComboBox cmbChargerFilter;
    private Button btnFilterStations;
    private DataGridView dgvStations;

    // Reservation controls
    private GroupBox grpMakeReservation;
    private Label lblResStation;
    private ComboBox cmbReservationStation;
    private Label lblResDate;
    private DateTimePicker dtpReservation;
    private Button btnReserve;
    private GroupBox grpMyReservations;
    private DataGridView dgvReservations;
    private Button btnCancelReservation;

    // Vehicles controls
    private GroupBox grpAddVehicle;
    private Label lblBrand;
    private TextBox txtBrand;
    private Label lblModel;
    private TextBox txtModel;
    private Label lblBattery;
    private TextBox txtBattery;
    private Button btnAddVehicle;
    private DataGridView dgvVehicles;
    private Button btnDeleteVehicle;

    // History controls
    private DataGridView dgvHistory;
    private Label lblTotalEnergy;
    private Label lblTotalCost;

    // Payment controls
    private GroupBox grpPayment;
    private Label lblSessionId;
    private TextBox txtSessionId;
    private Label lblAmount;
    private TextBox txtAmount;
    private Label lblPayMethod;
    private ComboBox cmbPaymentMethod;
    private Button btnPay;
    private DataGridView dgvPayments;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // Top bar
        pnlTopBar = new Panel();
        lblWelcome = new Label();
        btnLogout = new Button();

        // Tabs
        tabMain = new TabControl();
        tabDashboard = new TabPage();
        tabStations = new TabPage();
        tabReservation = new TabPage();
        tabVehicles = new TabPage();
        tabHistory = new TabPage();
        tabPayments = new TabPage();

        // Dashboard
        dgvDashboard = CreateDGV();
        lblTotalSpent = new Label();

        // Stations
        cmbChargerFilter = new ComboBox();
        btnFilterStations = new Button();
        dgvStations = CreateDGV();

        // Reservation
        grpMakeReservation = new GroupBox();
        lblResStation = new Label();
        cmbReservationStation = new ComboBox();
        lblResDate = new Label();
        dtpReservation = new DateTimePicker();
        btnReserve = new Button();
        grpMyReservations = new GroupBox();
        dgvReservations = CreateDGV();
        btnCancelReservation = new Button();

        // Vehicles
        grpAddVehicle = new GroupBox();
        lblBrand = new Label();
        txtBrand = new TextBox();
        lblModel = new Label();
        txtModel = new TextBox();
        lblBattery = new Label();
        txtBattery = new TextBox();
        btnAddVehicle = new Button();
        dgvVehicles = CreateDGV();
        btnDeleteVehicle = new Button();

        // History
        dgvHistory = CreateDGV();
        lblTotalEnergy = new Label();
        lblTotalCost = new Label();

        // Payments
        grpPayment = new GroupBox();
        lblSessionId = new Label();
        txtSessionId = new TextBox();
        lblAmount = new Label();
        txtAmount = new TextBox();
        lblPayMethod = new Label();
        cmbPaymentMethod = new ComboBox();
        btnPay = new Button();
        dgvPayments = CreateDGV();

        SuspendLayout();

        // ── Top bar ──────────────────────────────────────────────────
        pnlTopBar.BackColor = Color.FromArgb(30, 136, 229);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Height = 50;
        pnlTopBar.Controls.Add(lblWelcome);
        pnlTopBar.Controls.Add(btnLogout);

        lblWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.White;
        lblWelcome.Location = new Point(15, 13);
        lblWelcome.Size = new Size(600, 25);

        btnLogout.BackColor = Color.FromArgb(211, 47, 47);
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Size = new Size(100, 32);
        btnLogout.Text = "Çıkış";
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(880, 9);
        btnLogout.Click += btnLogout_Click;

        // ── TabControl ───────────────────────────────────────────────
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 9F);
        tabMain.Controls.AddRange(new TabPage[] {
            tabDashboard, tabStations, tabReservation,
            tabVehicles, tabHistory, tabPayments });
        tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;

        tabDashboard.Text = "Dashboard";
        tabStations.Text = "İstasyonlar";
        tabReservation.Text = "Rezervasyon";
        tabVehicles.Text = "Araçlarım";
        tabHistory.Text = "Şarj Geçmişi";
        tabPayments.Text = "Ödemeler";
        foreach (var t in tabMain.TabPages.Cast<TabPage>())
            t.Padding = new Padding(10);

        // ── Dashboard Tab ────────────────────────────────────────────
        dgvDashboard.Dock = DockStyle.Fill;
        lblTotalSpent.Dock = DockStyle.Bottom;
        lblTotalSpent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalSpent.Height = 30;
        lblTotalSpent.TextAlign = ContentAlignment.MiddleLeft;
        tabDashboard.Controls.AddRange(new Control[] { dgvDashboard, lblTotalSpent });

        // ── Stations Tab ─────────────────────────────────────────────
        var pnlStFilter = new Panel { Dock = DockStyle.Top, Height = 40 };
        var lblFilter = new Label { Text = "Şarj Tipi:", Location = new Point(0, 10), Size = new Size(70, 20) };
        cmbChargerFilter.Items.AddRange(new object[] { "Tümü", "AC Type 1", "AC Type 2", "DC Fast Charge" });
        cmbChargerFilter.SelectedIndex = 0;
        cmbChargerFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbChargerFilter.Location = new Point(75, 8);
        cmbChargerFilter.Size = new Size(160, 23);
        StyleButton(btnFilterStations, "Filtrele", Color.FromArgb(30, 136, 229));
        btnFilterStations.Location = new Point(245, 7);
        btnFilterStations.Size = new Size(90, 26);
        btnFilterStations.Click += btnFilterStations_Click;
        pnlStFilter.Controls.AddRange(new Control[] { lblFilter, cmbChargerFilter, btnFilterStations });
        dgvStations.Dock = DockStyle.Fill;
        tabStations.Controls.AddRange(new Control[] { dgvStations, pnlStFilter });

        // ── Reservation Tab ──────────────────────────────────────────
        grpMakeReservation.Text = "Rezervasyon Yap";
        grpMakeReservation.Dock = DockStyle.Top;
        grpMakeReservation.Height = 120;
        grpMakeReservation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lblResStation.Text = "İstasyon:";
        lblResStation.Location = new Point(10, 25);
        lblResStation.Size = new Size(70, 20);
        cmbReservationStation.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReservationStation.Location = new Point(85, 22);
        cmbReservationStation.Size = new Size(250, 23);
        lblResDate.Text = "Tarih/Saat:";
        lblResDate.Location = new Point(10, 60);
        lblResDate.Size = new Size(70, 20);
        dtpReservation.Location = new Point(85, 57);
        dtpReservation.Size = new Size(250, 23);
        dtpReservation.Format = DateTimePickerFormat.Custom;
        dtpReservation.CustomFormat = "dd.MM.yyyy HH:mm";
        dtpReservation.ShowUpDown = true;
        StyleButton(btnReserve, "Rezervasyon Yap", Color.FromArgb(76, 175, 80));
        btnReserve.Location = new Point(350, 22);
        btnReserve.Size = new Size(160, 55);
        btnReserve.Click += btnReserve_Click;
        grpMakeReservation.Controls.AddRange(new Control[] {
            lblResStation, cmbReservationStation, lblResDate, dtpReservation, btnReserve });

        grpMyReservations.Text = "Rezervasyonlarım";
        grpMyReservations.Dock = DockStyle.Fill;
        grpMyReservations.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvReservations.Dock = DockStyle.Fill;
        StyleButton(btnCancelReservation, "İptal Et", Color.FromArgb(211, 47, 47));
        btnCancelReservation.Dock = DockStyle.Bottom;
        btnCancelReservation.Height = 35;
        btnCancelReservation.Click += btnCancelReservation_Click;
        grpMyReservations.Controls.AddRange(new Control[] { dgvReservations, btnCancelReservation });

        tabReservation.Controls.AddRange(new Control[] { grpMyReservations, grpMakeReservation });

        // ── Vehicles Tab ─────────────────────────────────────────────
        grpAddVehicle.Text = "Araç Ekle";
        grpAddVehicle.Dock = DockStyle.Top;
        grpAddVehicle.Height = 80;
        grpAddVehicle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lblBrand.Text = "Marka:"; lblBrand.Location = new Point(10, 25); lblBrand.Size = new Size(50, 20);
        txtBrand.Location = new Point(65, 22); txtBrand.Size = new Size(120, 23);
        lblModel.Text = "Model:"; lblModel.Location = new Point(200, 25); lblModel.Size = new Size(45, 20);
        txtModel.Location = new Point(250, 22); txtModel.Size = new Size(120, 23);
        lblBattery.Text = "Batarya (kWh):"; lblBattery.Location = new Point(385, 25); lblBattery.Size = new Size(95, 20);
        txtBattery.Location = new Point(485, 22); txtBattery.Size = new Size(70, 23);
        StyleButton(btnAddVehicle, "Ekle", Color.FromArgb(76, 175, 80));
        btnAddVehicle.Location = new Point(570, 18);
        btnAddVehicle.Size = new Size(80, 30);
        btnAddVehicle.Click += btnAddVehicle_Click;
        grpAddVehicle.Controls.AddRange(new Control[] {
            lblBrand, txtBrand, lblModel, txtModel, lblBattery, txtBattery, btnAddVehicle });

        dgvVehicles.Dock = DockStyle.Fill;
        StyleButton(btnDeleteVehicle, "Seçili Aracı Sil", Color.FromArgb(211, 47, 47));
        btnDeleteVehicle.Dock = DockStyle.Bottom;
        btnDeleteVehicle.Height = 35;
        btnDeleteVehicle.Click += btnDeleteVehicle_Click;

        tabVehicles.Controls.AddRange(new Control[] { dgvVehicles, btnDeleteVehicle, grpAddVehicle });

        // ── History Tab ──────────────────────────────────────────────
        dgvHistory.Dock = DockStyle.Fill;
        var pnlHistSummary = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        lblTotalEnergy.Location = new Point(10, 10); lblTotalEnergy.Size = new Size(300, 20);
        lblTotalEnergy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalCost.Location = new Point(10, 35); lblTotalCost.Size = new Size(300, 20);
        lblTotalCost.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        pnlHistSummary.Controls.AddRange(new Control[] { lblTotalEnergy, lblTotalCost });
        tabHistory.Controls.AddRange(new Control[] { dgvHistory, pnlHistSummary });

        // ── Payments Tab ─────────────────────────────────────────────
        grpPayment.Text = "Ödeme Yap";
        grpPayment.Dock = DockStyle.Top;
        grpPayment.Height = 80;
        grpPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lblSessionId.Text = "Oturum ID:"; lblSessionId.Location = new Point(10, 25); lblSessionId.Size = new Size(75, 20);
        txtSessionId.Location = new Point(90, 22); txtSessionId.Size = new Size(70, 23);
        lblAmount.Text = "Tutar (₺):"; lblAmount.Location = new Point(175, 25); lblAmount.Size = new Size(65, 20);
        txtAmount.Location = new Point(245, 22); txtAmount.Size = new Size(80, 23);
        lblPayMethod.Text = "Yöntem:"; lblPayMethod.Location = new Point(340, 25); lblPayMethod.Size = new Size(55, 20);
        cmbPaymentMethod.Items.AddRange(new object[] { "Kredi Kartı", "Banka Kartı", "Nakit" });
        cmbPaymentMethod.SelectedIndex = 0;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.Location = new Point(400, 22);
        cmbPaymentMethod.Size = new Size(120, 23);
        StyleButton(btnPay, "Öde", Color.FromArgb(30, 136, 229));
        btnPay.Location = new Point(535, 18);
        btnPay.Size = new Size(80, 30);
        btnPay.Click += btnPay_Click;
        grpPayment.Controls.AddRange(new Control[] {
            lblSessionId, txtSessionId, lblAmount, txtAmount,
            lblPayMethod, cmbPaymentMethod, btnPay });

        dgvPayments.Dock = DockStyle.Fill;
        tabPayments.Controls.AddRange(new Control[] { dgvPayments, grpPayment });

        // ── Form ─────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabMain);
        Controls.Add(pnlTopBar);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "EV Şarj İstasyonu Yönetim Sistemi";
        Load += MainForm_Load;

        ResumeLayout(false);
    }

    private static DataGridView CreateDGV()
    {
        return new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            Font = new Font("Segoe UI", 9F)
        };
    }

    private static void StyleButton(Button btn, string text, Color backColor)
    {
        btn.BackColor = backColor;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.Text = text;
    }
}
```

- [ ] **Step 3: Build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED (AdminForm henüz yok)

---

### Task 8: AdminForm

**Files:**
- Create: `fatih-project/Forms/AdminForm.cs`
- Create: `fatih-project/Forms/AdminForm.Designer.cs`

- [ ] **Step 1: AdminForm.cs**

```csharp
using fatih_project.Models;
using fatih_project.Services;

namespace fatih_project.Forms;

public partial class AdminForm : Form
{
    private readonly StationService _stations = new();
    private readonly ReportService _reports = new();
    private readonly Data.UserRepository _users = new();

    public AdminForm()
    {
        InitializeComponent();
    }

    private void AdminForm_Load(object sender, EventArgs e)
    {
        lblAdminWelcome.Text = $"Admin: {Session.CurrentUser!.Name}";
        LoadStationManagement();
    }

    private void tabAdmin_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (tabAdmin.SelectedIndex)
        {
            case 0: LoadStationManagement(); break;
            case 1: LoadUsers(); break;
            case 2: break; // rapor kullanıcı butona basar
            case 3: LoadStats(); break;
        }
    }

    // ── İstasyon Yönetimi ──────────────────────────────────────────────
    private void LoadStationManagement()
    {
        dgvAdminStations.DataSource = _stations.GetAll().Select(s => new
        {
            s.StationID, s.StationName, s.Location, s.ChargerType,
            s.TotalSlots, s.AvailableSlots, Fiyat = $"{s.PricePerKWh:N2} ₺/kWh"
        }).ToList();
    }

    private void dgvAdminStations_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvAdminStations.CurrentRow == null) return;
        var row = dgvAdminStations.CurrentRow;
        txtAdminStationName.Text = row.Cells["StationName"].Value?.ToString();
        txtAdminLocation.Text = row.Cells["Location"].Value?.ToString();
        cmbAdminChargerType.Text = row.Cells["ChargerType"].Value?.ToString();
        numAdminSlots.Value = Convert.ToInt32(row.Cells["TotalSlots"].Value);
        numAdminPrice.Value = Convert.ToDecimal(
            row.Cells["Fiyat"].Value?.ToString()?.Replace(" ₺/kWh", "").Replace(",", ".") ?? "0");
    }

    private void btnAdminAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateStationForm(out var station)) return;
        _stations.Add(station);
        LoadStationManagement();
        ClearStationForm();
    }

    private void btnAdminUpdate_Click(object sender, EventArgs e)
    {
        if (dgvAdminStations.CurrentRow?.Cells["StationID"].Value is not int sid) return;
        if (!ValidateStationForm(out var station)) return;
        station.StationID = sid;
        _stations.Update(station);
        LoadStationManagement();
    }

    private void btnAdminDelete_Click(object sender, EventArgs e)
    {
        if (dgvAdminStations.CurrentRow?.Cells["StationID"].Value is not int sid) return;
        var confirm = MessageBox.Show("İstasyonu sil?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;
        _stations.Delete(sid);
        LoadStationManagement();
    }

    private bool ValidateStationForm(out Station station)
    {
        station = new Station();
        if (string.IsNullOrWhiteSpace(txtAdminStationName.Text) ||
            string.IsNullOrWhiteSpace(txtAdminLocation.Text))
        {
            MessageBox.Show("İstasyon adı ve konumu girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        station.StationName = txtAdminStationName.Text.Trim();
        station.Location = txtAdminLocation.Text.Trim();
        station.ChargerType = cmbAdminChargerType.Text;
        station.TotalSlots = (int)numAdminSlots.Value;
        station.PricePerKWh = numAdminPrice.Value;
        return true;
    }

    private void ClearStationForm()
    {
        txtAdminStationName.Clear(); txtAdminLocation.Clear();
        cmbAdminChargerType.SelectedIndex = 0;
        numAdminSlots.Value = 1; numAdminPrice.Value = 3;
    }

    // ── Kullanıcılar ───────────────────────────────────────────────────
    private void LoadUsers()
    {
        dgvUsers.DataSource = _users.GetAll().Select(u => new
        {
            u.UserID, u.Name, u.Email, u.PhoneNumber, u.Role
        }).ToList();
    }

    // ── Gelir Raporu ───────────────────────────────────────────────────
    private void btnGenerateRevenue_Click(object sender, EventArgs e)
    {
        var report = _reports.GetRevenue(dtpRevenueStart.Value.Date, dtpRevenueEnd.Value.Date.AddDays(1));
        dgvRevenue.DataSource = report.Select(r => new
        {
            İstasyon = r.StationName,
            ToplamÖdeme = r.TotalPayments,
            ToplamGelir = $"{r.TotalRevenue:N2} ₺"
        }).ToList();
        lblTotalRevenue.Text = $"Toplam Gelir: {report.Sum(r => r.TotalRevenue):N2} ₺";
    }

    // ── İstatistikler ──────────────────────────────────────────────────
    private void LoadStats()
    {
        dgvStats.DataSource = _reports.GetStationStats();
    }

    private void btnAdminLogout_Click(object sender, EventArgs e)
    {
        Session.RestartApp = true;
        Close();
    }
}
```

- [ ] **Step 2: AdminForm.Designer.cs**

```csharp
namespace fatih_project.Forms;

partial class AdminForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlTopBar;
    private Label lblAdminWelcome;
    private Button btnAdminLogout;
    private TabControl tabAdmin;
    private TabPage tabStationMgmt;
    private TabPage tabUsers;
    private TabPage tabRevenue;
    private TabPage tabStats;

    // Station management
    private DataGridView dgvAdminStations;
    private GroupBox grpStationForm;
    private Label lblAdminStationName;
    private TextBox txtAdminStationName;
    private Label lblAdminLocation;
    private TextBox txtAdminLocation;
    private Label lblAdminChargerType;
    private ComboBox cmbAdminChargerType;
    private Label lblAdminSlots;
    private NumericUpDown numAdminSlots;
    private Label lblAdminPrice;
    private NumericUpDown numAdminPrice;
    private Button btnAdminAdd;
    private Button btnAdminUpdate;
    private Button btnAdminDelete;

    // Users
    private DataGridView dgvUsers;

    // Revenue
    private Panel pnlRevFilter;
    private Label lblRevStart;
    private DateTimePicker dtpRevenueStart;
    private Label lblRevEnd;
    private DateTimePicker dtpRevenueEnd;
    private Button btnGenerateRevenue;
    private DataGridView dgvRevenue;
    private Label lblTotalRevenue;

    // Stats
    private Button btnRefreshStats;
    private DataGridView dgvStats;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTopBar = new Panel();
        lblAdminWelcome = new Label();
        btnAdminLogout = new Button();
        tabAdmin = new TabControl();
        tabStationMgmt = new TabPage();
        tabUsers = new TabPage();
        tabRevenue = new TabPage();
        tabStats = new TabPage();

        dgvAdminStations = CreateDGV();
        grpStationForm = new GroupBox();
        lblAdminStationName = new Label(); txtAdminStationName = new TextBox();
        lblAdminLocation = new Label(); txtAdminLocation = new TextBox();
        lblAdminChargerType = new Label(); cmbAdminChargerType = new ComboBox();
        lblAdminSlots = new Label(); numAdminSlots = new NumericUpDown();
        lblAdminPrice = new Label(); numAdminPrice = new NumericUpDown();
        btnAdminAdd = new Button(); btnAdminUpdate = new Button(); btnAdminDelete = new Button();

        dgvUsers = CreateDGV();

        pnlRevFilter = new Panel();
        lblRevStart = new Label(); dtpRevenueStart = new DateTimePicker();
        lblRevEnd = new Label(); dtpRevenueEnd = new DateTimePicker();
        btnGenerateRevenue = new Button();
        dgvRevenue = CreateDGV();
        lblTotalRevenue = new Label();

        btnRefreshStats = new Button();
        dgvStats = CreateDGV();

        SuspendLayout();

        // ── Top bar ──────────────────────────────────────────────────
        pnlTopBar.BackColor = Color.FromArgb(183, 28, 28);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Height = 50;
        lblAdminWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAdminWelcome.ForeColor = Color.White;
        lblAdminWelcome.Location = new Point(15, 13);
        lblAdminWelcome.Size = new Size(500, 25);
        StyleButton(btnAdminLogout, "Çıkış", Color.FromArgb(211, 47, 47));
        btnAdminLogout.Size = new Size(100, 32);
        btnAdminLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdminLogout.Location = new Point(880, 9);
        btnAdminLogout.Click += btnAdminLogout_Click;
        pnlTopBar.Controls.AddRange(new Control[] { lblAdminWelcome, btnAdminLogout });

        // ── TabControl ───────────────────────────────────────────────
        tabAdmin.Dock = DockStyle.Fill;
        tabAdmin.Font = new Font("Segoe UI", 9F);
        tabAdmin.Controls.AddRange(new TabPage[] { tabStationMgmt, tabUsers, tabRevenue, tabStats });
        tabAdmin.SelectedIndexChanged += tabAdmin_SelectedIndexChanged;

        tabStationMgmt.Text = "İstasyon Yönetimi";
        tabUsers.Text = "Kullanıcılar";
        tabRevenue.Text = "Gelir Raporu";
        tabStats.Text = "İstatistikler";
        foreach (var t in tabAdmin.TabPages.Cast<TabPage>())
            t.Padding = new Padding(8);

        // ── Station Management Tab ───────────────────────────────────
        grpStationForm.Text = "İstasyon Formu";
        grpStationForm.Dock = DockStyle.Top;
        grpStationForm.Height = 120;
        grpStationForm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        int x = 10;
        void AddAdminField(Label lbl, string text, Control ctrl, int width)
        {
            lbl.Text = text; lbl.Location = new Point(x, 22); lbl.Size = new Size(80, 18);
            lbl.Font = new Font("Segoe UI", 8F);
            ctrl.Location = new Point(x, 42); ctrl.Size = new Size(width, 23);
            x += width + 15;
        }

        AddAdminField(lblAdminStationName, "İstasyon Adı", txtAdminStationName, 150);
        AddAdminField(lblAdminLocation, "Konum", txtAdminLocation, 150);
        AddAdminField(lblAdminChargerType, "Şarj Tipi", cmbAdminChargerType, 130);
        cmbAdminChargerType.Items.AddRange(new object[] { "AC Type 1", "AC Type 2", "DC Fast Charge" });
        cmbAdminChargerType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAdminChargerType.SelectedIndex = 0;
        AddAdminField(lblAdminSlots, "Slot Sayısı", numAdminSlots, 60);
        numAdminSlots.Minimum = 1; numAdminSlots.Maximum = 50; numAdminSlots.Value = 1;
        AddAdminField(lblAdminPrice, "Fiyat (₺/kWh)", numAdminPrice, 70);
        numAdminPrice.Minimum = 0; numAdminPrice.Maximum = 99; numAdminPrice.DecimalPlaces = 2; numAdminPrice.Value = 3;

        StyleButton(btnAdminAdd, "Ekle", Color.FromArgb(76, 175, 80));
        btnAdminAdd.Location = new Point(10, 80); btnAdminAdd.Size = new Size(80, 28);
        btnAdminAdd.Click += btnAdminAdd_Click;

        StyleButton(btnAdminUpdate, "Güncelle", Color.FromArgb(255, 152, 0));
        btnAdminUpdate.Location = new Point(100, 80); btnAdminUpdate.Size = new Size(90, 28);
        btnAdminUpdate.Click += btnAdminUpdate_Click;

        StyleButton(btnAdminDelete, "Sil", Color.FromArgb(211, 47, 47));
        btnAdminDelete.Location = new Point(200, 80); btnAdminDelete.Size = new Size(80, 28);
        btnAdminDelete.Click += btnAdminDelete_Click;

        grpStationForm.Controls.AddRange(new Control[] {
            lblAdminStationName, txtAdminStationName,
            lblAdminLocation, txtAdminLocation,
            lblAdminChargerType, cmbAdminChargerType,
            lblAdminSlots, numAdminSlots,
            lblAdminPrice, numAdminPrice,
            btnAdminAdd, btnAdminUpdate, btnAdminDelete });

        dgvAdminStations.Dock = DockStyle.Fill;
        dgvAdminStations.SelectionChanged += dgvAdminStations_SelectionChanged;
        tabStationMgmt.Controls.AddRange(new Control[] { dgvAdminStations, grpStationForm });

        // ── Users Tab ────────────────────────────────────────────────
        dgvUsers.Dock = DockStyle.Fill;
        tabUsers.Controls.Add(dgvUsers);

        // ── Revenue Tab ──────────────────────────────────────────────
        pnlRevFilter.Dock = DockStyle.Top;
        pnlRevFilter.Height = 45;
        lblRevStart.Text = "Başlangıç:"; lblRevStart.Location = new Point(5, 12); lblRevStart.Size = new Size(70, 20);
        dtpRevenueStart.Location = new Point(80, 10); dtpRevenueStart.Size = new Size(140, 23);
        dtpRevenueStart.Format = DateTimePickerFormat.Short;
        dtpRevenueStart.Value = DateTime.Now.AddMonths(-1);
        lblRevEnd.Text = "Bitiş:"; lblRevEnd.Location = new Point(235, 12); lblRevEnd.Size = new Size(40, 20);
        dtpRevenueEnd.Location = new Point(280, 10); dtpRevenueEnd.Size = new Size(140, 23);
        dtpRevenueEnd.Format = DateTimePickerFormat.Short;
        StyleButton(btnGenerateRevenue, "Rapor Oluştur", Color.FromArgb(30, 136, 229));
        btnGenerateRevenue.Location = new Point(435, 8); btnGenerateRevenue.Size = new Size(130, 28);
        btnGenerateRevenue.Click += btnGenerateRevenue_Click;
        pnlRevFilter.Controls.AddRange(new Control[] {
            lblRevStart, dtpRevenueStart, lblRevEnd, dtpRevenueEnd, btnGenerateRevenue });

        dgvRevenue.Dock = DockStyle.Fill;
        lblTotalRevenue.Dock = DockStyle.Bottom;
        lblTotalRevenue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalRevenue.Height = 30;
        lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;
        tabRevenue.Controls.AddRange(new Control[] { dgvRevenue, lblTotalRevenue, pnlRevFilter });

        // ── Stats Tab ────────────────────────────────────────────────
        StyleButton(btnRefreshStats, "Yenile", Color.FromArgb(30, 136, 229));
        btnRefreshStats.Dock = DockStyle.Top;
        btnRefreshStats.Height = 35;
        btnRefreshStats.Click += (s, e) => LoadStats();
        dgvStats.Dock = DockStyle.Fill;
        tabStats.Controls.AddRange(new Control[] { dgvStats, btnRefreshStats });

        // ── Form ─────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabAdmin);
        Controls.Add(pnlTopBar);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "EV Şarj - Admin Panel";
        Load += AdminForm_Load;

        ResumeLayout(false);
    }

    private static DataGridView CreateDGV() => new()
    {
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        RowHeadersVisible = false,
        Font = new Font("Segoe UI", 9F)
    };

    private static void StyleButton(Button btn, string text, Color backColor)
    {
        btn.BackColor = backColor;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.Text = text;
    }
}
```

- [ ] **Step 3: Final build kontrol**

```
dotnet build
```
Expected: BUILD SUCCEEDED, 0 hata, 0 uyarı

---

### Task 9: Self-Review & Final Verification

- [ ] **Step 1: Spec coverage kontrol**

| Spec Gereksinimi | Task |
|---|---|
| Kullanıcı kayıt/giriş | Task 6 |
| Profil (araç ekleme) | Task 7 (Araçlarım tab) |
| İstasyon listeleme + filtre | Task 7 (İstasyonlar tab) |
| Rezervasyon oluştur/iptal | Task 7 (Rezervasyon tab) |
| Şarj geçmişi | Task 7 (Şarj Geçmişi tab) |
| Ödeme + fatura | Task 7 (Ödemeler tab) |
| Admin: istasyon ekle/sil/güncelle | Task 8 |
| Admin: kullanıcı listesi | Task 8 |
| Admin: gelir raporu | Task 8 |
| Admin: istatistikler | Task 8 |
| SHA-256 şifre | Task 5 AuthService |
| Stored Procedures (5 adet) | Task 2 |
| Triggers (3 adet) | Task 2 |
| LocalDB | Task 2 + 4 DatabaseHelper |

Tüm gereksinimler karşılanmış. ✓

- [ ] **Step 2: Uygulama başlat ve test et**

```
dotnet run
```

Manuel test sırası:
1. LoginForm açılır → `admin@ev.com` / `admin123` ile giriş → AdminForm açılır ✓
2. AdminForm'da İstasyon Yönetimi: örnek istasyonlar listede ✓
3. Yeni istasyon ekle → listede görünür ✓
4. AdminForm çıkış → LoginForm tekrar açılır ✓
5. Yeni kullanıcı kayıt ol (RegisterForm) ✓
6. Normal kullanıcı ile giriş → MainForm açılır ✓
7. İstasyonlar sekmesi: 5 örnek istasyon görünür ✓
8. Rezervasyon yap: istasyon seç → tarih seç → Rezervasyon Yap butonu ✓
9. Dashboard'da aktif rezervasyon görünür ✓
10. Araç ekle → listede görünür ✓
