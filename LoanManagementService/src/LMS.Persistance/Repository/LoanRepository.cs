using LMS.Abstraction;
using MongoDB.Driver;
using MongoDB.Bson.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace LMS.Persistance;

public class LoanRepository : ILoanRepository
{

    private readonly IMongoCollection<LoanDetails> _loanCollection;

    public LoanRepository(MongoDbContext context)
    {
        
         BsonClassMap.TryRegisterClassMap<LoanDetails>(cm =>
         {
             var type = typeof(LoanDetails);
             cm.AutoMap();
             cm.SetIgnoreExtraElements(true);
             cm.SetDiscriminator($"{type.FullName}, {type.Assembly.GetName().Name}");
             cm.SetIsRootClass(true);
         });
         BsonClassMap.TryRegisterClassMap<LoanScheduleItem>(cm =>
         {
             var type = typeof(LoanScheduleItem);
             cm.AutoMap();
             cm.SetIgnoreExtraElements(true);
             cm.SetDiscriminator($"{type.FullName}, {type.Assembly.GetName().Name}");
             cm.SetIsRootClass(false);
         });
        _loanCollection = context.LoanDetails;
    }

    

    
    public async Task StoreLoanInDb(ILoanApplicationRequest request, string loanNumber, string BorrowerId, decimal ProcessingFees)
    {
        try
        {
            LoanDetails loan = new LoanDetails
            {
                BorrowerId = BorrowerId,
                LoanId = loanNumber,
                // Borrower = request.Borrower,
                LoanType = request.Loantype,
                LoanAmount = request.LoanAmount,
                ProcessingFees = ProcessingFees,
                TenureInMonths = request.TenureInMonths,
                AnnualRate = request.AnnualRate,
                ApplicationDate = request.ApplicationDate,
                RepaymentFrequency = RepaymantEnum.Monthly
            };
            await _loanCollection.InsertOneAsync(loan);
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }

    public async Task<ILoanDetails> GetLastLoan()
    {
        ILoanDetails result = await _loanCollection.Find(x=>x.LoanId != null).SortByDescending(x => x.LoanId).FirstOrDefaultAsync();
        return result;
    }

    public async Task<ILoanDetails> GetLoanDetailsAsync(string LoanId)
    {
        ILoanDetails loan = await _loanCollection.Find(x => x.LoanId == LoanId).FirstOrDefaultAsync();
        return loan;
    }

    public async Task UpdateScheduleInLoan(string loanId, List<ILoanScheduleItem> schedule)
    {
        await _loanCollection.UpdateOneAsync(
            Builders<LoanDetails>.Filter.Eq(x => x.LoanId, loanId),
            Builders<LoanDetails>.Update.Set(x => x.Schedule ,schedule)
        );
    }
}
