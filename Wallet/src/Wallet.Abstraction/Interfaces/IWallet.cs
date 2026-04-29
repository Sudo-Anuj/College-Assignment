using System.Threading.Tasks;
using Wallet.Abstraction.Models;

namespace Wallet.Abstraction.Interfaces
{
    public interface IWallet
    {
        string WalletId { get; set; }
        decimal Balance { get; set; }
        string PIN { get; set; }
    }
}
