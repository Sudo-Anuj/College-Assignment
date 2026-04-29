namespace LMS.Abstraction;

public interface IUserRepository
{
    Task StoreUserInDb(IUserRegisterAndLoginRequest request);
    Task<IUser?> GetUserById(IUserRegisterAndLoginRequest request);
}