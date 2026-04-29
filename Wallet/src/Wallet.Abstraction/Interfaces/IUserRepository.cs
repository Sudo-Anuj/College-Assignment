using Wallet.Abstraction.Models;
namespace Wallet.Abstraction.Interfaces
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByMobileAsync(string mobile);
        Task<User?> GetByEmailAsync(string email);
        Task SaveAccessTokenAsync(string userId, string accessToken);

    }
}
