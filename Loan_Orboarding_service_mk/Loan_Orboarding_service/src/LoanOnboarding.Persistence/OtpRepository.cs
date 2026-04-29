using LoanOnboarding.Abstraction;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace LoanOnboarding.Persistence
{
    public class OtpRepository : IOtpRepository
    {
        private readonly IMongoCollection<EmailOtp> _otp;

        public OtpRepository(IMongoDatabase database)
        {
            _otp = database.GetCollection<EmailOtp>("EmailOtp");

            // TTL index to auto-remove expired OTPs
            _otp.Indexes.CreateOne(
                new CreateIndexModel<EmailOtp>(
                    Builders<EmailOtp>.IndexKeys.Ascending(x => x.ExpiryTime),
                    new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }));
        }

        public async Task SaveOtp(EmailOtp otp)
        {
            await _otp.InsertOneAsync(otp);
        }
// public async Task<EmailOtp?> GetLatestOtp(string userId, string email)
// {
//     return await _otp
//         .Find(x => x.userId == userId && x.email == email)
//         // .SortByDescending(x => x.ExpiryTime)
//         .FirstOrDefaultAsync();
// }
public async Task<EmailOtp?> GetLatestOtp(string userId, string email)
{
    var normalizedEmail = email.Trim().ToLower();
    var normalizedUserId = userId.Trim();

    return await _otp
        .Find(x => x.userId == normalizedUserId && x.email == normalizedEmail)
        .SortByDescending(x => x.ExpiryTime)
        .FirstOrDefaultAsync();
}
        public async Task UpdateOtp(EmailOtp otpEntity)
        {
            var filter = Builders<EmailOtp>.Filter.Eq(x => x.userId, otpEntity.userId);
            await _otp.ReplaceOneAsync(filter, otpEntity);
        }
    }
}