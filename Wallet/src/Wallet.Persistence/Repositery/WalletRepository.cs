using MongoDB.Driver;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;
using Wallet.Persistence.Context;


namespace Wallet.Persistence.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly IMongoCollection<Wallet.Abstraction.Models.Wallet> _wallets;
        private readonly IMongoCollection<Transaction> _transactions;


        public WalletRepository(MongoDbContext context)
        {
            _wallets = context.Wallet;
            _transactions = context.Transactions;
        }

        public async Task CreateWalletAsync(Abstraction.Models.Wallet wallet)
        {
            await _wallets.InsertOneAsync(wallet);
        }
        public async Task<Wallet.Abstraction.Models.Wallet?> GetByEmailAsync(string email)
        {
            return await _wallets
                .Find(w => w.Email == email)
                .FirstOrDefaultAsync();
        }

        public async Task<Wallet.Abstraction.Models.Wallet?> GetByUsernameAsync(string username)
        {
            return await _wallets
                .Find(w => w.Username == username)
                .FirstOrDefaultAsync();
        }
        public async Task<Wallet.Abstraction.Models.Wallet?> GetByWalletIdAsync(string walletId)
        {
            return await _wallets
                .Find(w => w.WalletId == walletId)
                .FirstOrDefaultAsync();
        }
        public async Task UpdateWalletAsync(Wallet.Abstraction.Models.Wallet wallet)
        {
            if (wallet == null)
                throw new ArgumentNullException(nameof(wallet));

            {
                await _wallets.ReplaceOneAsync(
                    w => w.WalletId == wallet.WalletId,
                    wallet
                );
            }
        }
        public async Task <List<Transaction>> GetTransactionHistory(TransactionHistoryRequest request)
        {
            List<Transaction> transactions = await _transactions
            .Find(t => t.WalletId == request.WalletId)
            .SortByDescending(t => t.CreatedAt)
            .ToListAsync();
            return transactions;
        }

    }
}
