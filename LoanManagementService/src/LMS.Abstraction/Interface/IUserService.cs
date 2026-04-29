namespace LMS.Abstraction;

public interface IUserService
{
    Task<IUserRegisterResponse> RegisterUserAsync(IUserRegisterAndLoginRequest request);
    Task <IUserLoginResponse> LoginUserAsync(IUserRegisterAndLoginRequest request);

}