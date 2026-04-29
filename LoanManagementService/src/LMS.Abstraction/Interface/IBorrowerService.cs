namespace LMS.Abstraction;

public interface IBorrowerService
{
    Task<IBorrower> ValidateAndStoreBorrowerInDb(IBorrower borrower);
}