namespace LoanOnboarding.Abstraction;

public interface IOtpRepository
{
     public Task SaveOtp(EmailOtp otp);
      Task UpdateOtp(EmailOtp otp);
       Task<EmailOtp?> GetLatestOtp(string userId,string email);
}