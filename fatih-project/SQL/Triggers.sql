-- trg_AfterReservation: Decrease AvailableSlots after reservation INSERT
CREATE OR ALTER TRIGGER trg_AfterReservation
ON Reservations AFTER INSERT AS BEGIN
    SET NOCOUNT ON;
    UPDATE Stations SET AvailableSlots = AvailableSlots - 1
    FROM Stations s JOIN inserted i ON s.StationID = i.StationID
    WHERE i.Status != 'cancelled';
END;
GO

-- trg_AfterCancelReservation: Restore AvailableSlots when Status set to 'cancelled'
CREATE OR ALTER TRIGGER trg_AfterCancelReservation
ON Reservations AFTER UPDATE AS BEGIN
    SET NOCOUNT ON;
    IF UPDATE(Status)
        UPDATE Stations SET AvailableSlots = AvailableSlots + 1
        FROM Stations s
        JOIN inserted i ON s.StationID = i.StationID
        JOIN deleted d ON d.ReservationID = i.ReservationID
        WHERE i.Status = 'cancelled' AND d.Status != 'cancelled';
END;
GO

-- trg_AfterPayment: Update TotalCost on ChargingSession after Payment INSERT
CREATE OR ALTER TRIGGER trg_AfterPayment
ON Payments AFTER INSERT AS BEGIN
    SET NOCOUNT ON;
    UPDATE ChargingSessions SET TotalCost = TotalCost + i.Amount
    FROM ChargingSessions cs JOIN inserted i ON cs.SessionID = i.SessionID;
END;
GO
