using System.ComponentModel.DataAnnotations;

namespace Banking.Domain.Entities;

public class Account
{
    public int Id { get; set; }

    [Required, MaxLength(16)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string OwnerFullName { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public bool IsActive { get; set; } = true;

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<TransactionLog> Transactions { get; set; } = new List<TransactionLog>();
}