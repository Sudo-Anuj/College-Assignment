namespace LoanOnboarding.Abstraction;

public interface IVerificationRepository
{
    Task<bool> CreateKyc(Verify verify);
    Task<Verify?> GetByEmail(string email);
    public Task<Verify?> GetLatestByUserId(string userId);
    Task Update(Verify verify);
   
}