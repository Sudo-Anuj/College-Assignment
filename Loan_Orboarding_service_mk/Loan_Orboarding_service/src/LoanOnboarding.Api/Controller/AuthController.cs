using LoanOnboarding.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LoanOnboarding.Api;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;


[ApiController]
[Route("api/onboarding")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("start")]
    public async Task<IActionResult> Start(OnboardingRequest req)
    {
        try
        {
            var result = await _authService.CreateUser(req);

            if (result.OnboardingMessage == "User already exists")
                return BadRequest(result);

            if (result.OnboardingMessage == "Password is required")
                return BadRequest(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Message = "Internal server error",
                Error = ex.Message
            });
        }
    }


    [HttpPost("kyc")]
    public async Task<IActionResult> Kyc([FromBody] KycRequest req)
    {
        Console.WriteLine("kyc api started");

        try
        {
            var result = await _authService.KycVerification(null, req);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }



    }
    [HttpPost("verify")]
    public async Task<IActionResult> Verify(VerificationRequest request)
    {

        Console.WriteLine("verify api started");
        try
        {
            var result = await _authService.Verification(null, request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // [HttpPost("login")]
    // public async Task<IActionResult> Login([FromBody] LoginRequest request)
    // {
    //     var user = await _authService.ValidateUser(request.UserName, request.Password);
    //     if (user == null)
    //         return Unauthorized("Invalid credentials");

    //     var token = GenerateJwtToken(user);
    //     return Ok(new { Token = token });
    // }

    // [HttpPost("kyc/verify-otp")]
    // public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest req)
    // {
    //     bool verified = await _authService.VerifyAadhaarOtp(null, req.Email, req.Otp);
    //     if (!verified)
    //         return BadRequest(new { verified = false, message = "OTP invalid or expired" });

    //     return Ok(new { verified = true, message = "Aadhaar verified successfully" });
    // }
    [HttpPost("final-status")]
    public async Task<IActionResult> FinalStatus([FromBody] FinalStatusRequest req)
    {
        Console.WriteLine("final-status api started");
        try
        {
            var result = await _authService.GetFinalStatus(req);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            }

            );
        }
    }

    // private string GenerateJwtToken(User user)
    // {
    //     var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET");
    //     var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
    //     var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
    //     var expiryMinutes = Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES");

    //     var claims = new[]
    //     {
    //         new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    //         new Claim(ClaimTypes.Name, user.UserName),
    //         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    //     };

    //     var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
    //     var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    //     var token = new JwtSecurityToken(
    //         issuer: issuer,
    //         audience: audience,
    //         claims: claims,
    //         expires: DateTime.Now.AddMinutes(Convert.ToDouble(expiryMinutes)),
    //         signingCredentials: creds
    //     );

    //     return new JwtSecurityTokenHandler().WriteToken(token);
    // }
}