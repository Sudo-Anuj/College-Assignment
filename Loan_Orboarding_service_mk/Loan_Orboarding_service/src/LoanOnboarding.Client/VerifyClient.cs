using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using LoanOnboarding.Abstraction;
using System.Threading.Tasks;
using System;

namespace LoanOnboarding.Client
{
    public class VerifyClient : IVerifyClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<VerifyClient> _logger;

        public VerifyClient(HttpClient httpClient, ILogger<VerifyClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<OnboardingResponse> RegisterAsync(OnboardingRequest request)
        {
            _logger.LogInformation("Calling Register API");
            var response = await _httpClient.PostAsJsonAsync("/api/onboarding/start", request);

            OnboardingResponse result = await response.Content.ReadFromJsonAsync<OnboardingResponse>();

            // if (!response.IsSuccessStatusCode)
            // {
            //     _logger.LogWarning("API returned error: {Message}", result?.OnboardingMessage);
            //     return result ?? new OnboardingResponse
            //     {
            //         OnboardingMessage = "Unknown error occurred"
            //     };
            // }

            return result!;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            Console.WriteLine("Calling Login API");
            var response = await _httpClient.PostAsJsonAsync(
                "/api/onboarding/login",
                new { username, password });

            // response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<User>();
        }

        public async Task<KycResult> SubmitKycAsync(KycRequest request)
        {
            _logger.LogInformation("Calling KYC API");
            var response = await _httpClient.PostAsJsonAsync("/api/onboarding/kyc", request);

            // response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<KycResult>()
                   ?? new KycResult { Verified = false, Message = "Unknown error" };
        }

        public async Task<VerificationResult> SubmitVerificationAsync(VerificationRequest request)
        {
            _logger.LogInformation("Calling Verification API");
            var response = await _httpClient.PostAsJsonAsync("/api/onboarding/verify", request);

            // response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<VerificationResult>()
                   ?? new VerificationResult { isverified = false, message = "Unknown error" };
        }

        public async Task<bool> VerifyAadhaarOtpAsync(string email, string otp)
        {
            _logger.LogInformation("Calling OTP verification API");
            var response = await _httpClient.PostAsJsonAsync(
                "/api/onboarding/kyc/verify-otp",
                new { email, otp });

            // response.EnsureSuccessStatusCode();
            return true;
        }

        public async Task<FinalStatusResponse> GetFinalStatusAsync(FinalStatusRequest req)

        {
            Console.WriteLine("Calling Final Status API");
            var response = await _httpClient.PostAsJsonAsync("/api/onboarding/final-status", req);

            // response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<FinalStatusResponse>()
                   ?? new FinalStatusResponse { finalStatus = false, message = "Unknown error", email = req.Email };
        }

    }
}