using Banking.Domain.Interfaces;

namespace Banking.Domain.Strategies;

public class PayaTransferFeeStrategy : IFeeCalculationStrategy
{
    public string TransferType => "Paya";
    public decimal CalculateFee(decimal amount) => Math.Max(2000m, amount * 0.0001m);
}