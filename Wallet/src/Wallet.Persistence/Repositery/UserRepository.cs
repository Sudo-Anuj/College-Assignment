using MongoDB.Driver;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Models;
using Wallet.Persistence.Context;


namespace Wallet.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;


        public UserRepository(MongoDbContext context)
        {
            _users = context.Database.GetCollection<User>("Users");
        }

        public async Task CreateUserAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _users
                .Find(u => u.Username == username)
                .FirstOrDefaultAsync();
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _users
                .Find(u => u.EmailAddress == email)
                .FirstOrDefaultAsync();
        }

        public async Task<User?> GetByMobileAsync(string mobile)
        {
            return await _users
                .Find(u => u.MobileNumber == mobile)
                .FirstOrDefaultAsync();
        }
        public async Task SaveAccessTokenAsync(string username, string accessToken)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Username, username);
            var update = Builders<User>.Update.Set(u => u.PlaidAccessToken, accessToken);
            await _users.UpdateOneAsync(filter, update);
        }
    }
}
