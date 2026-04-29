using System;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Wallet.Client.WalletClient;
namespace Wallet.Client
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWalletClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<WalletClientOptions>(configuration.GetSection("WalletClient"));
            services.AddHttpClient<IWalletClient, WalletClient.WalletClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<WalletClientOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);

                var httpContextAccessor = sp.GetRequiredService<IHttpContextAccessor>();

                var token = httpContextAccessor.HttpContext?
                   .Request.Headers["Authorization"]
                   .ToString();

                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        AuthenticationHeaderValue.Parse(token);
                }
            });
            return services;
        }
    }
}
