namespace LMS.Abstraction;

public class UserRegisterAndLoginRequest : IUserRegisterAndLoginRequest
{
    public string Username {get; set;}
    public string Password {get; set;}
}