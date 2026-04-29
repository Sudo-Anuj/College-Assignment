using LMS.Abstraction;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace LMS.Persistance;

public class BorrowerRepository : IBorrowerRepository
{
    public readonly IMongoCollection<Borrower> _borrowerCollection;
    public BorrowerRepository(MongoDbContext context)
    {
        BsonClassMap.TryRegisterClassMap<Borrower>(cm =>
        {
            var type = typeof(Borrower);
            cm.AutoMap();
            cm.SetIgnoreExtraElements(true);
            cm.SetDiscriminator($"{type.FullName}, {type.Assembly.GetName().Name}");
            cm.SetIsRootClass(false);
        });
        _borrowerCollection = context.BorrowerDetails;
    }

    public async Task RegisterBorrowerInDbAsync(Borrower borrower)
    {
        await _borrowerCollection.InsertOneAsync(borrower);
    }
    public async Task<IBorrower> GetUserByName (string name)
    {
        IBorrower user = await _borrowerCollection.Find(x => x.Name == name).FirstOrDefaultAsync();
        return user;
    }
    public async Task<IBorrower> GetLastBorrowerAsync()
    {
        return await _borrowerCollection.Find(x => true).SortByDescending(x => x.BorrowerId).Limit(1).FirstOrDefaultAsync();
    }
    public async Task<IBorrower> GetUserById (string Id)
    {
        IBorrower user = await _borrowerCollection.Find(x => x.BorrowerId == Id).FirstOrDefaultAsync();
        return user;
    }
}