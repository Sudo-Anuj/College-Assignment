using LoanOnboarding.Abstraction;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace LoanOnboarding.Persistence;

public class VerificationRepository : IVerificationRepository
{
    private readonly IMongoCollection<Verify> _verify;

    public VerificationRepository(IMongoDatabase database)
    {
        _verify = database.GetCollection<Verify>("Verify");
    }

    public async Task<bool> CreateKyc(Verify verify)
    {
        try
        {
            Console.WriteLine("Inserting Verification...");
            await _verify.InsertOneAsync(verify);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }



    public async Task<Verify?> GetLatestByUserId(string userId)
    {
        return await _verify
            .Find(v => v.userid == userId)
            // .SortByDescending(v => v.Id)
            .FirstOrDefaultAsync();
    }


    public async Task<Verify?> GetByEmail(string email)
    {
        var filter = Builders<Verify>.Filter.Eq(x => x.Email, email);

        return await _verify
            .Find(filter)
            // .SortByDescending(x => x.Id)
            .FirstOrDefaultAsync();
    }


    public async Task Update(Verify verify)
    {
        if (string.IsNullOrEmpty(verify.Id))
        {
            verify.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        }

        var filter = Builders<Verify>.Filter.Eq(x => x.Id, verify.Id);

        await _verify.ReplaceOneAsync(
            filter,
            verify,
            new ReplaceOptions { IsUpsert = true }
        );
    }

}