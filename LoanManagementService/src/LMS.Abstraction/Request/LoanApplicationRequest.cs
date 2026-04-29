using System.Text.Json.Serialization;
using LMS.Serialization;

namespace LMS.Abstraction;

public class LoanApplicationRequest : ILoanApplicationRequest
{
    [JsonConverter(typeof(InterfaceConverter<IBorrower, Borrower>))]
    public IBorrower Borrower {get; set;}
    public LoanTypeEnum Loantype {get; set;}
    public decimal LoanAmount {get; set;}
    public decimal TenureInMonths {get; set;}
    public decimal AnnualRate {get; set;}
    public DateOnly ApplicationDate {get; set;}
    public RepaymantEnum RepaymentFrequency {get; set;}
}