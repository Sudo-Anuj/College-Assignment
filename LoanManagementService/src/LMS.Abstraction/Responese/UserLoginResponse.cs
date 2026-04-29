namespace LMS.Abstraction;

public class UserLoginResponse : IUserLoginResponse
{
    public string message {get; set;}
    public string token {get; set;}
}