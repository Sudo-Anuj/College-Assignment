namespace LMS.Abstraction;

public interface IUser
{
    string Username {get;}
    string Password {get;}
    string Role {get;} 
}