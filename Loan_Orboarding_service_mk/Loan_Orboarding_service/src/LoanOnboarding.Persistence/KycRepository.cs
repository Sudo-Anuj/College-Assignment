using LoanOnboarding.Abstraction;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace LoanOnboarding.Persistence
{
    public class KycRepository : IKycRepository
    {
        private readonly IMongoCollection<Kyc> _kyc;

        public KycRepository(IMongoDatabase database)
        {
            _kyc = database.GetCollection<Kyc>("Kyc");
        }

        public async Task CreateKyc(Kyc kyc)
        {
            await _kyc.InsertOneAsync(kyc);
        }

        public async Task<Kyc?> GetLatestByUserId(string userId)
        {
            return await _kyc
                .Find(k => k.UserId == userId)
                .SortByDescending(k => k.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateKyc(Kyc kyc)
        {
            var filter = Builders<Kyc>.Filter.Eq(x => x.Id, kyc.Id);

            await _kyc.ReplaceOneAsync(
                filter,
                kyc,
                new ReplaceOptions { IsUpsert = true }
            );
        }


        public async Task<Kyc?> GetLatestByEmail(string email)
        {
            var filter = Builders<Kyc>.Filter.Eq(x => x.Email, email);
            return await _kyc
                         .Find(filter)
                         .SortByDescending(x => x.CreatedAt) // newest first
                         .FirstOrDefaultAsync();
        }

        public async Task<Kyc?> GetByAadhar(string aadhar)
        {
            var filter = Builders<Kyc>.Filter.Eq(x => x.AadharNumber, aadhar);
            return await _kyc.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<Kyc?> GetByPan(string pan)
        {
            var filter = Builders<Kyc>.Filter.Eq(x => x.PanNumber, pan);
            return await _kyc.Find(filter).FirstOrDefaultAsync();
        }



        public async Task<Kyc?> GetExistingUser(string name, string email, string pan, string aadhar)
        {
            var filter = Builders<Kyc>.Filter.And(
                Builders<Kyc>.Filter.Eq(x => x.Name, name),
                Builders<Kyc>.Filter.Eq(x => x.Email, email),
                Builders<Kyc>.Filter.Eq(x => x.PanNumber, pan),
                Builders<Kyc>.Filter.Eq(x => x.AadharNumber, aadhar)
            );

            return await _kyc.Find(filter).FirstOrDefaultAsync();
        }



        public async Task Update(Kyc kyc)
        {
            var filter = Builders<Kyc>.Filter.Eq(x => x.Email, kyc.Email);

            var update = Builders<Kyc>.Update
                .Set(x => x.PanNumber, kyc.PanNumber)
                .Set(x => x.AadharNumber, kyc.AadharNumber)
                .Set(x => x.IsVerified, kyc.IsVerified)
                .Set(x => x.Message, kyc.Message)
                .Set(x => x.Name, kyc.Name);

            await _kyc.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true });
        }
    }
}