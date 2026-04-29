using System.Linq.Expressions;
using Wallet.Abstraction;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;
using Wallet.Abstraction.Response;
using Wallet.Persistence.Context;

namespace Wallet.Service.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly MongoDbContext _mongoDbcontext;

    public WalletService(IWalletRepository walletRepository, MongoDbContext mongoDbContext)
    {
        _walletRepository = walletRepository;
        _mongoDbcontext = mongoDbContext;
    }

    public async Task<WalletResponse> CreateWallet(CreateWalletRequest request, string username)
    {
        if (request == null) throw new Exception("Request Body Cannot be null");

        if (string.IsNullOrWhiteSpace(username)) throw new Exception("Username is Required");

        if (string.IsNullOrWhiteSpace(request.FullName)) throw new Exception("Full name is required");

        if (string.IsNullOrWhiteSpace(request.Email)) throw new Exception("Email is required");

        if (request.Age <= 18) throw new Exception("Age must be greater than 0");

        if (string.IsNullOrWhiteSpace(request.MobileNumber)) throw new Exception("Mobile number is required");

        if (string.IsNullOrWhiteSpace(request.PIN) || request.PIN.Length != 4) throw new Exception("PIN must be 4 digits");

        if (request.Balance < 0) throw new Exception("Initial balance cannot be negative");

        var existingWallet = await _walletRepository.GetByUsernameAsync(username);

        if (existingWallet != null) throw new Exception("User already has a wallet");

        // Check duplicate Email
        var existingEmail = await _walletRepository.GetByEmailAsync(request.Email);

        if (existingEmail != null) throw new Exception("Email already exists");

        string walletId = GenerateWalletId(request.FullName, request.Dob);

        Abstraction.Models.Wallet wallet = new Wallet.Abstraction.Models.Wallet
        {
            // Keep existing fields
            WalletId = walletId,   // Will be 0 if auto-generated
            Username = username,
            Balance = request.Balance,
            PIN = request.PIN,

            // Newly Added Fields
            FullName = request.FullName,
            Email = request.Email,
            Age = request.Age,
            Address = request.Address,
            MobileNumber = request.MobileNumber,
            Dob = request.Dob
        };

        await _walletRepository.CreateWalletAsync(wallet);

        return new WalletResponse
        {
            Message = "Wallet created successfully"
        };
    }

    private string GenerateWalletId(string fullName, DateTime dob)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full Name is required to generate WalletId");

        // Get first two letters of the name, uppercase
        string initials = fullName.Length >= 2
            ? fullName.Substring(0, 2).ToUpper()
            : fullName.ToUpper().PadRight(2, 'X'); // pad if name < 2 letters

        // Format DOB as ddMMyyyy
        string dobPart = dob.ToString("ddMMyyyy");

        // Get current timestamp in yyyyMMddHHmmss format
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");

        // Combine all parts
        return $"{initials}{dobPart}{timestamp}";
    }

    public async Task<CreditWalletResponse> CreditWalletAsync(CreditWalletRequest request)
    {
        if (request == null) throw new Exception("Request body cannot be null");

        if (string.IsNullOrWhiteSpace(request.WalletId)) throw new Exception("WalletId is required");

        var wallet = await _walletRepository.GetByWalletIdAsync(request.WalletId);

        if (wallet == null) throw new Exception("Wallet Not found for crediting the amount");

        if (string.IsNullOrWhiteSpace(request.WalletId)) throw new Exception("WalletId is required");

        if (request.Amount <= 0) throw new Exception("Credit amount must be greater than zero");
        wallet.Balance += request.Amount;

        await _walletRepository.UpdateWalletAsync(wallet);

        var transaction = new Transaction
        {
            WalletId = request.WalletId,
            Type = "Credit",
            Amount = request.Amount,
            CreatedAt = DateTime.UtcNow
        };
        await _mongoDbcontext.Transactions.InsertOneAsync(transaction);

        return new CreditWalletResponse
        {
            Message = "Amount Credited Succesfully"
        };
    }
    public async Task<DebitWalletResponse> DebitWalletAsync(DebitWalletRequest request)
    {
        if (request == null) throw new Exception("Request body cannot be null");

        if (string.IsNullOrWhiteSpace(request.WalletId)) throw new Exception("WalletId is required");

        if (request.Amount <= 0) throw new Exception("Debit amount must be greater than zero");

        var wallet = await _walletRepository.GetByWalletIdAsync(request.WalletId);
        if (wallet == null) throw new Exception("Wallet not found");

        if (wallet.PIN != request.PIN) throw new Exception("Incorrect PIN");

        if (wallet.Balance < request.Amount) throw new Exception("Insufficient Balance");

        wallet.Balance -= request.Amount;
        await _walletRepository.UpdateWalletAsync(wallet);

        Transaction transaction = new Transaction
        {
            WalletId = request.WalletId,
            Type = "Debit",
            Amount = request.Amount,
            CreatedAt = DateTime.UtcNow
        };

        await _mongoDbcontext.Transactions.InsertOneAsync(transaction);

        return new DebitWalletResponse
        {
            Message = "Amount Debited Succesfully",
            Balance = (decimal)wallet.Balance
        };
    }

    public async Task<GetBalanceResponse> GetBalanceAsync(GetBalanceRequest request)
    {
        var wallet = await _walletRepository.GetByWalletIdAsync(request.walletId);

        if (wallet == null) throw new Exception("Wallet Not Found");

        if (string.IsNullOrWhiteSpace(request.walletId)) throw new Exception("WalletId is required");

        if (wallet.PIN != request.PIN) throw new Exception("Incorrect PIN");

        return new GetBalanceResponse
        {
            Balance = (decimal)wallet.Balance,
            Message = "Balance fetched Succesfully"
        };
    }
    public async Task<List<Transaction>> GetTransactionHistory(TransactionHistoryRequest request)
    {
        var wallet = await _walletRepository.GetByWalletIdAsync(request.WalletId);
        if (wallet == null) throw new Exception("Wallet does not exists");

        List<Transaction> response = await _walletRepository.GetTransactionHistory(request);
        return response;
    }


}
