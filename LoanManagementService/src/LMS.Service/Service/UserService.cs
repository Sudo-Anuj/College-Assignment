using DnsClient;
using LMS.Abstraction;

namespace LMS.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly Abstraction.IAuthService _authService;
    public UserService(IUserRepository userRepository, Abstraction.IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }
    public async Task<IUserRegisterResponse> RegisterUserAsync(IUserRegisterAndLoginRequest request)
    {
        IUser? user = await _userRepository.GetUserById(request);
        if (user != null)
        {
            throw new Exception("User with same name already exists");
        }
        try {
            
            await _userRepository.StoreUserInDb(request);
            return new UserRegisterResponse
            {
                Message = "User Registered Successfully"
            };
        }
        catch (Exception e)
        {
            throw new Exception($"DataBase error : {e.Message}");
        }
    }
    public async Task <IUserLoginResponse> LoginUserAsync(IUserRegisterAndLoginRequest request)
    {
        IUser? user = await _userRepository.GetUserById(request);
        if(user==null) throw new Exception($"No User with {request.Username} found");
        IUser? validUser = ValidateUser(user,request);
        if(validUser == null) throw new Exception("Invalid Password");
        string token = _authService.GenerateToken(validUser);
        return new UserLoginResponse
        {
            message = "User Login Successful",
            token = token
        };
    }

    private IUser? ValidateUser(IUser user ,IUserRegisterAndLoginRequest request)
    {
        if(user.Password == request.Password) return user;
        return null;
    }
}