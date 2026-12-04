using Banking.Domain.Interfaces;

namespace Banking.Domain.Strategies;

public class InternalTransferFeeStrategy : IFeeCalculationStrategy
{
    public string TransferType => "Internal";
    public decimal CalculateFee(decimal amount) => amount <= 10_000_000m ? 600m : 1200m;
}