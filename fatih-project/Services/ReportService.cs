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
