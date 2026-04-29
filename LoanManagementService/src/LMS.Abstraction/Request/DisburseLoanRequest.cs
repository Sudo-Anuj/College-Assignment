using System.ComponentModel.DataAnnotations;

namespace LMS.Abstraction;

public class DisburseLoanRequest : IDisburseLoanRequest
{
    public required string WalletId {get; set;}
    public required string LoanId {get; set;}
    public required string BorrowerId {get; set;}
    public decimal DisbursementAmount {get; set;}
}