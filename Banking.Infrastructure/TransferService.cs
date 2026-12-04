using Banking.Domain.Entities;
using Banking.Domain.Interfaces;
using Banking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Banking.Infrastructure.Services;

public class TransferService : ITransferService
{
    private readonly BankingDbContext _context;
    private readonly IEnumerable<IFeeCalculationStrategy> _feeStrategies;

    public TransferService(BankingDbContext context, IEnumerable<IFeeCalculationStrategy> feeStrategies)
    {
        _context = context;
        _feeStrategies = feeStrategies;
    }

    public async Task<TransactionLog> ExecuteTransferAsync(string fromAccountNum, string toAccountNum, decimal amount, string transferType)
    {
        if (amount <= 0)
            throw new ArgumentException("مبلغ انتقال باید بزرگتر از صفر باشد.");

        if (fromAccountNum == toAccountNum)
            throw new InvalidOperationException("حساب مبدا و مقصد نمی‌توانند یکسان باشند.");

        var strategy = _feeStrategies.FirstOrDefault(s => s.TransferType.Equals(transferType, StringComparison.OrdinalIgnoreCase))
                       ?? throw new ArgumentException("نوع انتقال نامعتبر است.");

        decimal fee = strategy.CalculateFee(amount);
        decimal totalDeduction = amount + fee;

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        try
        {
            var source = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == fromAccountNum)
                         ?? throw new KeyNotFoundException("حساب مبدا یافت نشد.");

            var destination = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == toAccountNum)
                              ?? throw new KeyNotFoundException("حساب مقصد یافت نشد.");

            if (!source.IsActive || !destination.IsActive)
                throw new InvalidOperationException("یکی از حساب‌ها مسدود است.");

            if (source.Balance < totalDeduction)
                throw new InvalidOperationException("موجودی حساب برای مبلغ انتقال و کارمزد کافی نیست.");

            source.Balance -= totalDeduction;
            destination.Balance += amount;

            var log = new TransactionLog
            {
                SourceAccountId = source.Id,
                DestinationAccountId = destination.Id,
                Amount = amount,
                Fee = fee,
                Status = "Success"
            };

            _context.TransactionLogs.Add(log);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return log;
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException("تداخل هم‌زمانی در تراکنش رخ داد. لطفاً مجدداً تلاش کنید.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<TransactionLog>> GetAccountStatementAsync(string accountNumber)
    {
        var account = await _context.Accounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber)
            ?? throw new KeyNotFoundException("حساب یافت نشد.");

        return await _context.TransactionLogs.AsNoTracking()
            .Where(t => t.SourceAccountId == account.Id || t.DestinationAccountId == account.Id)
            .OrderByDescending(t => t.CreatedAt)
            .Take(20)
            .ToListAsync();
    }
}