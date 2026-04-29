using System.Threading.Tasks;
using LoanOnboarding.Abstraction;

public interface IAuthService
{
  Task<OnboardingResponse> CreateUser(OnboardingRequest req);

  Task<KycResult> KycVerification(string userId, KycRequest req);

  Task<VerificationResult> Verification(string userId, VerificationRequest req);

  Task<User?> ValidateUser(string userName, string password);

  Task<FinalStatusResponse> GetFinalStatus(FinalStatusRequest req);

}
