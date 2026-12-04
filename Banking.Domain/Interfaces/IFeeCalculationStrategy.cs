namespace Banking.Domain.Interfaces;

public interface IFeeCalculationStrategy
{
    string TransferType { get; }
    decimal CalculateFee(decimal amount);
}