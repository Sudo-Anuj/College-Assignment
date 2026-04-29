using System;
using System.Net.Http.Json;
using DnsClient.Internal;
using Microsoft.Extensions.Logging;
using Wallet.Abstraction;
using Wallet.Abstraction.Interfaces;
using Wallet.Abstraction.Request;
namespace Wallet.Client.WalletClient
{
    public class WalletClient : IWalletClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WalletClient> _logger;
        public WalletClient(HttpClient httpClient, ILogger<WalletClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<CreditWalletResponse> CreditWalletAsync(CreditWalletRequest request)
        {
            _logger.LogInformation("Calling Wallet Credit API");
            var response = await _httpClient.PostAsJsonAsync("/api/credit", request);
            // response.EnsureSuccessStatusCode();

            CreditWalletResponse? clientResponse = await response.Content.ReadFromJsonAsync<CreditWalletResponse>();
            return (clientResponse != null) ? clientResponse : null;
        }

        public async Task<DebitWalletResponse> DebitWalletAsync(DebitWalletRequest request)
        {
            _logger.LogInformation("Calling Wallet Debit API");
            var response = await _httpClient.PostAsJsonAsync("/api/debit", request);
            // response.EnsureSuccessStatusCode();
            
            DebitWalletResponse? clientResponse = await response.Content.ReadFromJsonAsync<DebitWalletResponse>();
            return(clientResponse != null) ? clientResponse : null;
        }

        public async Task<GetBalanceResponse?> GetBalanceAsync(GetBalanceRequest request)
        {
            _logger.LogInformation("Calling Wallet Balance API");
            var response = await _httpClient.PostAsJsonAsync("/api/balance", request);
            // response.EnsureSuccessStatusCode();

            GetBalanceResponse? clientResponse = await response.Content.ReadFromJsonAsync<GetBalanceResponse>();
            return (clientResponse != null) ? clientResponse : null;
        }
    }
}
