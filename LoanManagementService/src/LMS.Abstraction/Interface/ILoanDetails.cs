using System.Text.Json.Serialization;
using LMS.Serialization;
namespace LMS.Abstraction;

public interface ILoanDetails
{
    string BorrowerId { get; }
    string LoanId { get; }
    // [JsonConverter(typeof(Serialization.InterfaceConverter<IBorrower, Borrower>))]
    // IBorrower Borrower {get;}
    LoanTypeEnum LoanType { get; }
    decimal LoanAmount { get; }
    decimal ProcessingFees { get; }
    decimal TenureInMonths { get; }
    decimal AnnualRate { get; }
    DateOnly ApplicationDate { get; }
    RepaymantEnum RepaymentFrequency { get; }
    [JsonConverter(typeof(InterfaceListConverter<ILoanScheduleItem, LoanScheduleItem>))]
    List<ILoanScheduleItem>? Schedule { get; }

}