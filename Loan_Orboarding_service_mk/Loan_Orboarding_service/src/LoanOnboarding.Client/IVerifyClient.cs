using System.Threading.Tasks;
using LoanOnboarding.Abstraction;
namespace LoanOnboarding.Client
{
    public interface IVerifyClient
    {
        // -------------------------------
        // REGISTER / ONBOARDING
        // -------------------------------
        Task<OnboardingResponse> RegisterAsync(OnboardingRequest request);

        // -------------------------------
        // LOGIN
        // -------------------------------
        Task<User?> LoginAsync(string username, string password);

        // -------------------------------
        // KYC
        // -------------------------------
        Task<KycResult> SubmitKycAsync(KycRequest request);

        // -------------------------------
        // FINANCIAL / OTHER VERIFICATION
        // -------------------------------
        Task<VerificationResult> SubmitVerificationAsync(VerificationRequest request);

        // -------------------------------
        // AADHAAR OTP VERIFICATION
        // -------------------------------
        Task<bool> VerifyAadhaarOtpAsync(string email, string otp);

        // -------------------------------
        // FINAL STATUS
        // -------------------------------
        Task<FinalStatusResponse> GetFinalStatusAsync(FinalStatusRequest req);
    }
}