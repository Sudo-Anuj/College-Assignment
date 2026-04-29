using LMS.Abstraction;

namespace LMS.Service;

public class BorrowerService : IBorrowerService
{
    private readonly IBorrowerRepository _borrowerRepository;

    public BorrowerService(IBorrowerRepository borrowerRepository)
    {
        _borrowerRepository = borrowerRepository;
    }

    public async Task<IBorrower> ValidateAndStoreBorrowerInDb(IBorrower borrower)
    {
        IBorrower? previouslyRegisteredUser = await _borrowerRepository.GetUserByName(borrower.Name); 
        // match with the existing user
        if (previouslyRegisteredUser != null && MatchBorrower(previouslyRegisteredUser, borrower))
        {
            return previouslyRegisteredUser;
        }
        // if not then create a new user
        else
        {
            // fetch last user created, and append the last number to gewnerate nunmber
            IBorrower? lastUser = await _borrowerRepository.GetLastBorrowerAsync();
            string nextBorroweId = await GenerateBorrowerId(lastUser);
            Borrower newBorrower = new Borrower
            {
                BorrowerId = nextBorroweId,
                Name = borrower.Name,
                AnnualIncome = borrower.AnnualIncome,
                AgeInYears = borrower.AgeInYears,
                CreditScore = borrower.CreditScore,
                PAN = borrower.PAN,
                AadharNumber = borrower.AadharNumber,
                Email = borrower.Email
            };
            await _borrowerRepository.RegisterBorrowerInDbAsync(newBorrower);
            return newBorrower;
        }
    }

    // To generate Next BorrowerId || Generates "UN0001" if Default
    private async Task<string> GenerateBorrowerId(IBorrower borrower)
    {
        if (borrower == null)
            return "UN0001";
        else
        {
            string? lastUser = borrower.BorrowerId;
            int nextUser = int.Parse(lastUser.Substring(4));
            return $"UN{(nextUser + 1):D4}";
        }
    }

    // match request user with the database user
    private bool MatchBorrower(IBorrower dbBorrower, IBorrower requestBorrower)
    {
        if (dbBorrower.Name == requestBorrower.Name
        && dbBorrower.PAN == requestBorrower.PAN
        && dbBorrower.AadharNumber == requestBorrower.AadharNumber
        && dbBorrower.AgeInYears == requestBorrower.AgeInYears
        )
        {
            return true;
        }
        return false;
    }

}