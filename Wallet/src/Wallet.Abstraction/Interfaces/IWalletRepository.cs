using System.Threading.Tasks;
using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;

namespace Wallet.Abstraction.Interfaces
{
    public interface IWalletRepository
    {
        Task CreateWalletAsync(Wallet.Abstraction.Models.Wallet wallet);
        Task<Wallet.Abstraction.Models.Wallet?> GetByUsernameAsync(string username);
        Task<Wallet.Abstraction.Models.Wallet?> GetByWalletIdAsync(string WalletId);
        Task UpdateWalletAsync(Models.Wallet wallet);
        Task<Wallet.Abstraction.Models.Wallet> GetByEmailAsync(string email);
         Task <List<Transaction>> GetTransactionHistory(TransactionHistoryRequest request);

    }
}
