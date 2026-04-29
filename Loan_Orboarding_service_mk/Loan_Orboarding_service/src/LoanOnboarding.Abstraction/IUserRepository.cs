namespace LoanOnboarding.Abstraction;

public interface IUserRepository
{
    Task<User?> GetUser(string userName);
    Task CreateUser(User user);
    Task<User> GetUserByName(string username);
}