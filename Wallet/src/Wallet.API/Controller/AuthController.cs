using System;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Request;
namespace Wallet.API.Controller
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        
        public AuthController(IAuthService authService)
        {
            _authService = authService;
           
        }
        [HttpPost("register")]
        public async Task<ActionResult> RegisterAsync([FromBody] CreateRequest request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                return Ok(new { message = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }

        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
        {

            try
            {
                var token = await _authService.LoginAsync(request);
                return Ok(new { token });
            }
            catch (Exception ex)
            {

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // [Authorize]
        // [HttpGet("me")]
        // public async Task<IActionResult> GetCurrentUser()
        // {
        //     var username = User.Identity?.Name;

        //     if (string.IsNullOrEmpty(username))
        //         return Unauthorized();

        //     var user = await _authService.GetUserByUsernameAsync(username);

        //     if (user == null)
        //         return NotFound();

        //     // ADD THIS LINE (this was missing in your code)
        //     var wallet = await _walletRepository.GetByUsernameAsync(username);

        //     return Ok(new
        //     {
        //         username = user.Username,
        //         fullName = user.FullName,
        //         emailAddress = user.EmailAddress,
        //         age = user.Age,
        //         mobileNumber = user.MobileNumber,
        //         walletId = wallet?.WalletId
        //     });
        // }

        // [HttpGet("bank-auth")]
        // public async Task<IActionResult> GetBankAuth([FromQuery] string username)
        // {
        //     // Fetch user from DB
        //     var user = await _authService.GetUserByUsernameAsync(username);

        //     if (user == null)
        //         return BadRequest("User not found");

        //     if (string.IsNullOrEmpty(user.PlaidAccessToken))
        //         return BadRequest("Access token not set. Exchange public token first.");

        //     // Call Plaid Auth API using saved access token
        //     var result = await _authService.GetBankAuthAsync(user.PlaidAccessToken);

        //     return Ok(result);
        // }
        // [HttpPost("create-link-token")]
        // public async Task<IActionResult> CreateLinkToken()
        // {
        //     try
        //     {
        //         var linkToken = await _authService.CreateLinkTokenAsync();
        //         return Ok(linkToken); // returns { link_token: "..." }
        //     }
        //     catch (Exception ex)
        //     {
        //         return BadRequest(new { error = ex.Message });
        //     }
        // }


        // [HttpPost("exchange-public-token")]
        // public async Task<IActionResult> ExchangePublicToken([FromBody] ExchangeTokenRequest request)
        // {
        //     if (request == null || string.IsNullOrEmpty(request.PublicToken))
        //         return BadRequest("PublicToken is required");

        //     using var http = new HttpClient();
        //     var response = await http.PostAsJsonAsync(
        //         "https://sandbox.plaid.com/item/public_token/exchange",
        //         new
        //         {
        //             client_id = _configuration["Plaid:ClientId"],
        //             secret = _configuration["Plaid:Secret"],
        //             public_token = request.PublicToken
        //         });

        //     var data = await response.Content.ReadFromJsonAsync<JsonElement>();
        //     string accessToken = data.GetProperty("access_token").GetString();

        //     // Save accessToken in your DB for the user
        //     await _userRepository.SaveAccessTokenAsync(request.UserId, accessToken);

        //     return Ok(new { accessToken });
        // }

    }

}

