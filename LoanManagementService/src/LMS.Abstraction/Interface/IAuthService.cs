namespace LMS.Abstraction;

public interface IAuthService
{
    string GenerateToken(IUser request);
}