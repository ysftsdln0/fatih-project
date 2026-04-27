namespace fatih_project.Models;

public class Payment
{
    public int PaymentID { get; set; }
    public int SessionID { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}
