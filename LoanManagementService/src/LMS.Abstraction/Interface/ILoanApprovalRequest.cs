namespace LMS.Abstraction;

public interface ILoanApprovalRequest
{
    string LoanId {get;}
    string BorrowerName {get;}
    string BorrowerId {get;}
    decimal ApprovalAmount {get;}
}