using Microsoft.Extensions.Configuration;
using LoanOnboarding.Abstraction;
using MongoDB.Driver;
namespace LoanOnboarding.Persistence;

public class MongoDBContext
{
  private readonly IMongoDatabase _database;
  public MongoDBContext(IConfiguration configuration)
  {
    var connectionstring = configuration["ConnectionString"] ?? throw new Exception("Connection Failed");
    var databaseName = configuration["DatabaseName"] ?? throw new Exception("database is not found");
    var client = new MongoClient(connectionstring);
    _database = client.GetDatabase(databaseName);

  }

  public IMongoCollection<OnboardingResponse> Users =>
 _database.GetCollection<OnboardingResponse>("Users");
  public IMongoCollection<OnboardingResponse> Kyc =>
_database.GetCollection<OnboardingResponse>("Kycs");
  public IMongoCollection<OnboardingResponse> Verify =>
_database.GetCollection<OnboardingResponse>("Verify");
}