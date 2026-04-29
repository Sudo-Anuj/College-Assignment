using LMS.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api;

[ApiController]
[Route("/user")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUserAsync ([FromBody] UserRegisterAndLoginRequest request)
    {
        try
        {
            IUserRegisterResponse response = await _userService.RegisterUserAsync(request); 
            return Ok( new
            {
                response
            });
        }
        catch (Exception e)
        {
            return BadRequest(
                new
                {
                    message = e.Message
                }
            );
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUserAsync ([FromBody] UserRegisterAndLoginRequest request)
    {
        try
        {
            IUserLoginResponse response = await _userService.LoginUserAsync(request);
            return Ok (new 
                {
                    response
                }
            );
        }
        catch(Exception e)
        {
            return BadRequest(
                new
                {
                    StatusCode = 400,
                    message = e.Message
                }
            );
        }
    }
}