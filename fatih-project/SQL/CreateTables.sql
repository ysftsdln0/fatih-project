-- EV Charging Station Management System - Table Definitions

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    PhoneNumber NVARCHAR(20),
    Role NVARCHAR(10) NOT NULL DEFAULT 'user'
        CHECK (Role IN ('user','admin'))
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Vehicles' AND xtype='U')
CREATE TABLE Vehicles (
    VehicleID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    BatteryCapacity DECIMAL(5,2) NOT NULL
);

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
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reservations' AND xtype='U')
CREATE TABLE Reservations (
    ReservationID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL REFERENCES Users(UserID),
    StationID INT NOT NULL REFERENCES Stations(StationID),
    ReservationDate DATETIME NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'pending'
        CHECK (Status IN ('pending','active','cancelled','completed'))
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChargingSessions' AND xtype='U')
CREATE TABLE ChargingSessions (
    SessionID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL REFERENCES Users(UserID),
    StationID INT NOT NULL REFERENCES Stations(StationID),
    StartTime DATETIME NOT NULL,
    EndTime DATETIME,
    EnergyConsumed DECIMAL(8,2) DEFAULT 0,
    TotalCost DECIMAL(10,2) DEFAULT 0
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Payments' AND xtype='U')
CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    SessionID INT NOT NULL REFERENCES ChargingSessions(SessionID),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(50) NOT NULL
);
