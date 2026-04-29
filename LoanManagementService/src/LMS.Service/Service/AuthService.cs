using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LMS.Abstraction;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace LMS.Service;

public class AuthService : Abstraction.IAuthService
{
    private readonly string _jwtSecret; 
    public AuthService(IConfiguration configuration)
    {
        _jwtSecret = configuration["JWT_SECRET"];

        if (_jwtSecret == null)
            throw new Exception("Config failed at Authentication");

    }



    public string GenerateToken(IUser user)
    {
        List<Claim> claim = new List<Claim>
        {
            new Claim(ClaimTypes.Name , user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        SymmetricSecurityKey key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSecret) 
        );
        

        var creds = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims : claim,
            expires : DateTime.Now.AddMinutes(60), // can vary time using config
            signingCredentials : creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
}