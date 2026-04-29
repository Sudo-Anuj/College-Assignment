namespace LMS.Abstraction;

public interface IDisburseLoanRequest
{
    string WalletId {get;}
    string LoanId {get;}
    string BorrowerId {get;}
    decimal DisbursementAmount {get;}
}