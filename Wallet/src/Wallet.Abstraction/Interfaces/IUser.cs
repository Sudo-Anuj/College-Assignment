using System.Threading.Tasks;
using Wallet.Abstraction.Models;

namespace Wallet.Abstraction.Interfaces
{
    public interface IUser
    {
        string Username { get; set; }

        string PasswordHash { get; set; }
    }
}
