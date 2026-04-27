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
