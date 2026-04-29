using System;
using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;
using Wallet.Abstraction.Response;
namespace Wallet.Abstraction.Interfaces
{
    public interface IWalletService
    {
        Task<WalletResponse> CreateWallet(CreateWalletRequest request, string username);
        Task<CreditWalletResponse> CreditWalletAsync(CreditWalletRequest request);
        Task<DebitWalletResponse> DebitWalletAsync(DebitWalletRequest request);
        Task<GetBalanceResponse> GetBalanceAsync(GetBalanceRequest request);
        Task<List<Transaction>> GetTransactionHistory(TransactionHistoryRequest request);
    }
}
