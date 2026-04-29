using System.Security.Cryptography.X509Certificates;
using LMS.Abstraction;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace LMS.Persistance;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _userCollection;

    public UserRepository(MongoDbContext context)
    {
        BsonClassMap.TryRegisterClassMap<User>(cm=>
        {
            var type = typeof(User);
            cm.AutoMap();
            cm.SetIgnoreExtraElements(true);
        });
        _userCollection = context.UserLogin;
    }

    public async Task StoreUserInDb(IUserRegisterAndLoginRequest request)
    {
        try
        {
            await _userCollection.InsertOneAsync(
                new User
                {
                    Username = request.Username,
                    Password = request.Password,
                    Role = "User"
                }
            );
        }
        catch(Exception e)
        {
            throw new Exception(e.Message);
        }
    }

    public async Task<IUser?> GetUserById(IUserRegisterAndLoginRequest request)
    {
        IUser response = await _userCollection.Find(x => x.Username == request.Username).FirstOrDefaultAsync();
        if(response == null) return null;
        return response;
    }
}