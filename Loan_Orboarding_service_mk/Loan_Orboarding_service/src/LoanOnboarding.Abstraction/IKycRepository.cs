namespace LoanOnboarding.Abstraction
{

    public interface IKycRepository
    {
        public Task CreateKyc(Kyc kyc);

        Task<Kyc?> GetLatestByUserId(string userId);
        Task UpdateKyc(Kyc kyc);

        Task<Kyc?> GetLatestByEmail(string email);
        Task<Kyc?> GetExistingUser(string name, string email, string pan, string aadhar);
        Task<Kyc?> GetByPan(string pan);
        Task<Kyc?> GetByAadhar(string aadhar);
        Task Update(Kyc kyc);
    }
}