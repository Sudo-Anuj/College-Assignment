namespace LMS.Abstraction;

public interface ILoanApplicationResponse
{
    string Message {get;}
    string LoanNumber {get;}
    LoanTypeEnum LoanType {get;}
    LoanStatusEnum Status {get;}
}