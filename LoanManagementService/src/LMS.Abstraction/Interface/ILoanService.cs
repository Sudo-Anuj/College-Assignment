namespace LMS.Abstraction;

public interface ILoanService
{
    Task<ILoanApplicationResponse> ApplyForLoanAsync (ILoanApplicationRequest request);
    Task <ILoanDetails> GetLoanDetailsAsync (string LoanId);
    Task<ILoanDetails> ApproveLoanAsync (ILoanApprovalRequest request);
    Task<WalletServiceResponse> DisburseMoneyInWalletAfterValidation(DisburseLoanRequest request);
}