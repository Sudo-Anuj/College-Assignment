namespace LoanOnboarding.Abstraction
{
    public interface IFinalStatusRepository
    {
        Task<FinalStatus> GetByUserId(string userId);
        Task CreateOrUpdate(FinalStatus status);
    }
}