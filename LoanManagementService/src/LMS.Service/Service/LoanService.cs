using LMS.Abstraction;
using LoanOnboarding.Client;
using Microsoft.Extensions.Logging;
using LoanOnboarding.Abstraction;
using Wallet.Abstraction;
using Wallet.Client.WalletClient;
using Wallet.Abstraction.Request;


namespace LMS.Service;

public class LoanService : ILoanService
{
    const decimal ProcessingFees = 2000;
    private readonly ILoanRepository _loanRepository;
    private readonly IBorrowerService _borrowerService;
    private readonly IBorrowerRepository _borrowerRepository;
    private readonly IWalletClient _walletClient;
    private readonly IVerifyClient _verifyClient;

    public LoanService(
        ILoanRepository loanRepository,
        IBorrowerService borrowerService,
        IBorrowerRepository borrowerRepository,
        IWalletClient walletClient,
        IVerifyClient verifyClient)
    {
        _loanRepository = loanRepository;
        _borrowerService = borrowerService;
        _borrowerRepository = borrowerRepository;
        _walletClient = walletClient;
        _verifyClient = verifyClient;
    }

    // To check the loan from the DB, Generate next LoanId and BorrowerId and store the next Loan in DB, Generate Response.
    public async Task<ILoanApplicationResponse> ApplyForLoanAsync(ILoanApplicationRequest request)
    {
        ILoanDetails lastLoan = await _loanRepository.GetLastLoan();
        string loanNumber = GetNextLoanNumber(lastLoan);
        IBorrower borrower = await _borrowerService.ValidateAndStoreBorrowerInDb(request.Borrower);
        await _loanRepository.StoreLoanInDb(request, loanNumber, borrower.BorrowerId, ProcessingFees);

        return new LoanApplicationResponse
        {
            Message = "Loan Applied Successfully",
            LoanNumber = loanNumber,
            LoanType = request.Loantype,
            Status = LoanStatusEnum.Applied
        };
    }

    // To generate Next LoanNumber || Generates "LN0001" if Default
    private string GetNextLoanNumber(ILoanDetails? loan)
    {
        if (loan == null)
            return "LN0001";
        string lastDate = loan.LoanId;
        int nextIntPart = int.Parse(lastDate.Substring(2));
        return $"LN{(nextIntPart + 1):D4}";
    }

    // gets the loan by loanid 
    public async Task<ILoanDetails> GetLoanDetailsAsync(string LoanId)
    {
        ILoanDetails response = await _loanRepository.GetLoanDetailsAsync(LoanId);
        return response;
    }

    public async Task<ILoanDetails> ApproveLoanAsync(ILoanApprovalRequest request)
    {
        // get the loan detials 
        ILoanDetails loan = await _loanRepository.GetLoanDetailsAsync(request.LoanId)
        ?? throw new Exception($"No Loan with Id {request.LoanId} found");

        IBorrower borrower = await _borrowerRepository.GetUserById(loan.BorrowerId)
        ?? throw new Exception($"No Bporrower with Id {request.BorrowerId} found");

        FinalStatusResponse finalStatus = new();
        try
        {
            finalStatus = await _verifyClient.GetFinalStatusAsync(new FinalStatusRequest
            {
                Name = borrower.Name,
                Age = borrower.AgeInYears,
                CreditScore = borrower.CreditScore,
                AadharNumber = borrower.AadharNumber,
                Email = borrower.Email,
                Income = (int)borrower.AnnualIncome,
                PanNumber = borrower.PAN
            });
        }
        catch
        {
            throw new Exception("Onboarding Service is not providing Appropiate responses. ");
        }
        // validate if the loan is from the same user or not
        if (loan.LoanId == request.LoanId && loan.BorrowerId == request.BorrowerId)
        {
            if (finalStatus.finalStatus)
            {// base EMI Calculations
                decimal monthlyRate = loan.AnnualRate * 30 / 360 / 100;
                // calculating numerator and denominator separately for PMT formula
                decimal numerator = loan.LoanAmount * monthlyRate;
                decimal denominator = 1 - (decimal)Math.Pow((double)(1 + monthlyRate), (double)-loan.TenureInMonths);
                decimal emi = numerator / denominator;
                decimal outstandingPrincipal = loan.LoanAmount;
                List<ILoanScheduleItem> schedule = new List<ILoanScheduleItem>();
                // loop to generate the loan schedule 
                for (int i = 1; i <= loan.TenureInMonths; i++)
                {
                    decimal interestComponent = outstandingPrincipal * monthlyRate;
                    outstandingPrincipal -= emi - interestComponent;
                    schedule.Add(new LoanScheduleItem
                    {
                        InstallmentNumber = i,
                        EmiDue = Math.Round(emi, 2),
                        OutstandingDue = Math.Round(emi, 2),
                        DueDate = loan.ApplicationDate.AddMonths(i),
                        RemainingPrincipal = Math.Round(outstandingPrincipal, 2),
                        InterestComponent = Math.Round(interestComponent, 2),
                        PrincipalComponent = Math.Round(emi - interestComponent, 2),
                        PaymentStatus = PaymentStatusEnum.Unpaid
                    });
                    // append loan item to 
                }
                await _loanRepository.UpdateScheduleInLoan(loan.LoanId, schedule);
                ILoanDetails updatedLoan = await _loanRepository.GetLoanDetailsAsync(request.LoanId);
                return updatedLoan;
            }
            else
            {
                throw new Exception("Onboarding Service Verification Failed!");
            }
        }
        else
        {
            throw new Exception("Borrower ID is not valid for the given Loan ID");
        }



    }

    public async Task<WalletServiceResponse> DisburseMoneyInWalletAfterValidation(DisburseLoanRequest request)
    {
        bool response = false;
        try
        {
            ILoanDetails loan = await _loanRepository.GetLoanDetailsAsync(request.LoanId);
            response = await _walletClient.CreditWalletAsync(new CreditWalletRequest { WalletId = request.WalletId, Amount = loan.LoanAmount });
            return response ? new WalletServiceResponse
            {
                Message = "Account Credited Successfully"
            }
            : new WalletServiceResponse
            {
                Message = "Kuch to diikat ho agyi bhai (FAAAAAAAAAAA)"
            };
        }
        catch
        {
            throw new Exception("Wallet service not responded");
        }

    }

}
