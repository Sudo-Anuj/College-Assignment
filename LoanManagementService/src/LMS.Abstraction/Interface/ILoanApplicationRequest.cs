using System.Text.Json.Serialization;
using LMS.Serialization;

namespace LMS.Abstraction;

public interface ILoanApplicationRequest
{
    [JsonConverter(typeof(InterfaceConverter<IBorrower, Borrower>))]
    IBorrower Borrower {get;}
    LoanTypeEnum Loantype {get;}
    decimal LoanAmount {get;}
    decimal TenureInMonths {get;}
    decimal AnnualRate {get;}
    DateOnly ApplicationDate {get;}
    RepaymantEnum RepaymentFrequency {get;}
}