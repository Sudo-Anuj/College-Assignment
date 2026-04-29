namespace LMS.Abstraction;

public interface IBorrowerRepository
{
    Task<IBorrower> GetUserByName (string name);
    Task<IBorrower> GetLastBorrowerAsync();
    Task RegisterBorrowerInDbAsync(Borrower borrower);
    Task<IBorrower> GetUserById (string Id);
}