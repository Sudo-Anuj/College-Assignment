using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using LMS.Abstraction;


namespace LMS.Persistance;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    public MongoDbContext(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MONGODB_CONNECTION_STRING"]);
        _database = client.GetDatabase(configuration["DATABASE_NAME"]);
    }

    public IMongoCollection<LoanDetails> LoanDetails => 
    _database.GetCollection<LoanDetails>("LoanDetails");

    public IMongoCollection<User> UserLogin => 
    _database.GetCollection<User>("UserDetails");

    public IMongoCollection<Borrower> BorrowerDetails => 
    _database.GetCollection<Borrower>("BorrowerDetails");

}