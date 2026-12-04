namespace Banking.Domain.Entities;

public class TransactionLog
{
    public long Id { get; set; }
    public string TrackingCode { get; set; } = Guid.NewGuid().ToString("N")[..12].ToUpper();
    public int SourceAccountId { get; set; }
    public int DestinationAccountId { get; set; }
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Success";
}