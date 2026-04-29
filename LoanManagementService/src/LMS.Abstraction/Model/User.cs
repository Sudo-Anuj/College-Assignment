namespace LMS.Abstraction;

public class User : IUser
{
    public string Username {get; set;}
    public string Password {get; set;}
    public string Role {get; set;} = "User";
}