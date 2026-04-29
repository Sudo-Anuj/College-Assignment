namespace LMS.Abstraction;

public interface ILoanRepository
{
    Task StoreLoanInDb(ILoanApplicationRequest request, string loanNumber, string BorrowerId, decimal ProcessingFees);
    Task<ILoanDetails> GetLastLoan();
    Task<ILoanDetails> GetLoanDetailsAsync(string LoanId);
    Task UpdateScheduleInLoan(string loanId, List<ILoanScheduleItem> schedule);
}