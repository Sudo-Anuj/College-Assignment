using System.ComponentModel.DataAnnotations;

namespace LMS.Abstraction;

public class LoanApprovalRequest : ILoanApprovalRequest
{
    [Required]
    public string LoanId {get; set;} = null!;
    [Required]
    public string BorrowerName {get; set;} = null!;
    public string BorrowerId {get; set;} = null!;
    [Required]
    public decimal ApprovalAmount {get; set;}
}