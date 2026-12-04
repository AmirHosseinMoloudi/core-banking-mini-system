using Banking.Domain.Entities;

namespace Banking.Domain.Interfaces;

public interface ITransferService
{
    Task<TransactionLog> ExecuteTransferAsync(string fromAccount, string toAccount, decimal amount, string transferType);
    Task<IEnumerable<TransactionLog>> GetAccountStatementAsync(string accountNumber);
}