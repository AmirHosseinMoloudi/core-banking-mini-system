using System.Runtime.Serialization;
using System.ServiceModel;

namespace Banking.LegacyWcf;

[ServiceContract]
public interface IBankingLegacyService
{
    [OperationContract]
    AccountInquiryResponse GetAccountBalance(string accountNumber);
}

[DataContract]
public class AccountInquiryResponse
{
    [DataMember]
    public string AccountNumber { get; set; } = string.Empty;

    [DataMember]
    public decimal AvailableBalance { get; set; }

    [DataMember]
    public string Currency { get; set; } = "IRR";
}