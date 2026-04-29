using System.Text.Json.Serialization;

namespace LMS.Abstraction;

public class LoanDetails : ILoanDetails
{
    public string BorrowerId { get; set; } = null!;
    public string LoanId { get; set; } = null!;

    // [JsonConverter(typeof(Serialization.InterfaceConverter<IBorrower, Borrower>))]
    // public IBorrower Borrower {get; set;}
    public LoanTypeEnum LoanType { get; set; }
    public decimal LoanAmount { get; set; }
    public decimal ProcessingFees { get; set; }
    public decimal TenureInMonths { get; set; }
    public decimal AnnualRate { get; set; }
    public DateOnly ApplicationDate { get; set; }
    public RepaymantEnum RepaymentFrequency { get; set; }
    public decimal FundedAmount { get; set; }
    [JsonConverter(typeof(Serialization.InterfaceConverter<ILoanScheduleItem, LoanScheduleItem>))]
    public List<ILoanScheduleItem>? Schedule { get; set; }

}