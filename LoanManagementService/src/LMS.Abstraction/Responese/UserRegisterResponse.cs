namespace LMS.Abstraction;

public class UserRegisterResponse : IUserRegisterResponse
{
    public int StatusCode {get; set;}
    public string Message {get; set;} =null!;
}