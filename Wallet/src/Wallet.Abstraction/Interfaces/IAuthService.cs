using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;
using Wallet.Abstraction.Response;
namespace Wallet.Abstraction.Interfaces
{
    public interface IAuthService
    {
        Task<RegisterResponse> RegisterAsync(CreateRequest request);
        Task<string> LoginAsync(LoginRequest request);
        Task<User?> GetUserByUsernameAsync(string username);
        //Task<string> GetBankAuthAsync(string accessToken);
        //Task<string> CreateLinkTokenAsync();
        //Task<string> ExchangePublicTokenAsync(string accessToken);

    }
}
