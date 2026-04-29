namespace LMS.Abstraction;

public class LoanApplicationResponse : ILoanApplicationResponse
{
    public string Message {get; set;} = null!;
    public string LoanNumber {get; set;} = null!;
    public LoanTypeEnum LoanType {get; set;}
    public LoanStatusEnum Status {get; set;} = LoanStatusEnum.Applied;
}