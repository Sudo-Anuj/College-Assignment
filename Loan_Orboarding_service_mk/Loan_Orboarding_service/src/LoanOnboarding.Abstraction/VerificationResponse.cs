namespace LoanOnboarding.Abstraction
{
    public class VerificationResponse
    {
        public string UserId { get; set; }
        public int Age { get; set; }
        public int Income { get; set; }
        public int CreditScore { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
    }
}