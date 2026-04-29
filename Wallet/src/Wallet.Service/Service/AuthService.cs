using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Wallet.Abstraction;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Models;
using Wallet.Abstraction.Request;
using Wallet.Abstraction.Response;



namespace Wallet.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepositery;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;


        public AuthService(IUserRepository userRepository, IConfiguration configuration, HttpClient httpClient)
        {
            _userRepositery = userRepository;
            _configuration = configuration;
            _httpClient = httpClient;

        }
        public async Task<RegisterResponse> RegisterAsync(CreateRequest request)
        {
            if (request == null) throw new Exception("Request Body cannot be null");

            var existingUser = await _userRepositery.GetByUsernameAsync(request.Username);

            if (existingUser != null) throw new Exception("User already exists");

            var existingEmailUser = await _userRepositery.GetByEmailAsync(request.EmailAddress);
            if (existingEmailUser != null) throw new Exception("Email already registered");

            var existingMobileUser = await _userRepositery.GetByMobileAsync(request.MobileNumber);
            if (existingMobileUser != null) throw new Exception("Mobile number already registered");
            


            var user = new User
            {
                FullName = request.FullName,
                Username = request.Username,
                PasswordHash = HashPassword(request.Password),
                EmailAddress = request.EmailAddress,
                Age = request.Age,
                MobileNumber = request.MobileNumber
            };

            await _userRepositery.CreateUserAsync(user);

            return new RegisterResponse
            {
                Message = "User registered successfully"
            };

        }
        public async Task<string> LoginAsync(LoginRequest request)
        {
            var user = await _userRepositery.GetByUsernameAsync(request.Username);

            if (user == null) throw new Exception("No user found");

            if (user.PasswordHash != HashPassword(request.Password)) throw new Exception("Invalid password");

            var token = GenerateJwtToken(request.Username);
            return token;

            // return new LoginResponse
            // {
            //     Token = token
            // };

        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public string GenerateJwtToken(string username)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name , username )

            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _userRepositery.GetByUsernameAsync(username);
        }
    

        // Third Party Integration (Implemented but commented for now)


        // public async Task<string> GetBankAuthAsync(string accessToken)
        // {
        //     var requestBody = new
        //     {
        //         client_id = _configuration["Plaid:ClientId"],
        //         secret = _configuration["Plaid:Secret"],
        //         access_token = accessToken
        //     };

        //     var response = await _httpClient.PostAsJsonAsync(
        //         "https://sandbox.plaid.com/auth/get",
        //         requestBody);

        //     if (!response.IsSuccessStatusCode)
        //     {
        //         var error = await response.Content.ReadAsStringAsync();
        //         throw new Exception($"Plaid error: {error}");
        //     }

        //     return await response.Content.ReadAsStringAsync();
        // }
        // public async Task<string> ExchangePublicTokenAsync(string publicToken)
        // {
        //     var requestBody = new
        //     {
        //         client_id = _configuration["Plaid:ClientId"],
        //         secret = _configuration["Plaid:Secret"],
        //         public_token = publicToken
        //     };

        //     var response = await _httpClient.PostAsJsonAsync(
        //         "https://sandbox.plaid.com/item/public_token/exchange",
        //         requestBody);

        //     response.EnsureSuccessStatusCode();

        //     var content = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        //     string accessToken = content["access_token"].ToString();

        //     // TODO: Save accessToken to your DB associated with the user
        //     return accessToken;
        //}

        // public async Task<string> CreateLinkTokenAsync()
        // {
        //     var requestBody = new
        //     {
        //         client_id = _configuration["Plaid:ClientId"],
        //         secret = _configuration["Plaid:Secret"],
        //         client_name = "My Wallet App",
        //         language = "en",
        //         country_codes = new string[] { "US" },
        //         user = new { client_user_id = "unique-user-id-123" },
        //         products = new string[] { "auth" }
        //     };

        //     var response = await _httpClient.PostAsJsonAsync(
        //         "https://sandbox.plaid.com/link/token/create",
        //         requestBody);

        //     response.EnsureSuccessStatusCode();
        //     var content = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        //     return content["link_token"].ToString();
        // }



    }

}
