using Wallet.Abstraction;
using Wallet.Abstraction.Request;
namespace Wallet.Client.WalletClient
{
    public interface IWalletClient
    {
        Task<CreditWalletResponse> CreditWalletAsync(CreditWalletRequest request);
        Task<DebitWalletResponse> DebitWalletAsync(DebitWalletRequest request);
        Task<GetBalanceResponse?> GetBalanceAsync(GetBalanceRequest request);

    }
}
