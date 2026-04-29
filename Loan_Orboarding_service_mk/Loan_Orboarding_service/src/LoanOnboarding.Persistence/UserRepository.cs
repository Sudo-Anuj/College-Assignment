using LoanOnboarding.Abstraction;
using MongoDB.Driver;

namespace LoanOnboarding.Persistence;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;

    public UserRepository(IMongoDatabase database)
    {
        _users = database.GetCollection<User>("Users");
    }

    public async Task<User?> GetUser(string Id)
    {
        return await _users
            .Find(x => x.Id == Id)
            .FirstOrDefaultAsync();
    }

    public async Task CreateUser(User user)
    {
        Console.WriteLine("inserting user");
        await _users.InsertOneAsync(user);
        Console.WriteLine("Inserted");
    }
    public async Task<User> GetUserById(string id)
    {
        return await _users
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<User> GetUserByName(string username)
    {
        return await _users
            .Find(x => x.UserName == username)
            .FirstOrDefaultAsync();
    }
}