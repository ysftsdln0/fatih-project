-- sp_CreateReservation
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
END;
GO

-- sp_CancelReservation
CREATE OR ALTER PROCEDURE sp_CancelReservation
    @ReservationID INT
AS BEGIN
    SET NOCOUNT ON;
    UPDATE Reservations SET Status = 'cancelled'
    WHERE ReservationID = @ReservationID;
END;
GO

-- sp_GetUserHistory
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
END;
GO

-- sp_GetRevenueReport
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
END;
GO

-- sp_GetStationStats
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
END;
GO
