using System.Threading.Tasks;
using LoanOnboarding.Abstraction;
// using LoanOnboarding.Service;
using MongoDB.Driver;

namespace LoanOnboarding.Service.Repository
{
    public class FinalStatusRepository : IFinalStatusRepository
    {
        private readonly IMongoCollection<FinalStatus> _collection;

        public FinalStatusRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<FinalStatus>("FinalStatus");
        }

        public async Task<FinalStatus> GetByUserId(string userId)
        {
            return await _collection.Find(f => f.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task CreateOrUpdate(FinalStatus status)
        {
            var existing = await _collection.Find(f => f.UserId == status.UserId).FirstOrDefaultAsync();
            if (existing == null)
            {
                await _collection.InsertOneAsync(status);
            }
            else
            {
                status.Id = existing.Id; // preserve Id for update
                await _collection.ReplaceOneAsync(f => f.Id == existing.Id, status);
            }
        }
    }
}