using System;
using Microsoft.Extensions.DependencyInjection;

namespace LoanOnboarding.Client
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLoanOnboardingClient(
            this IServiceCollection services,
            string baseUrl)
        {
            services.AddHttpClient<IVerifyClient, VerifyClient>(client =>
            {
                client.BaseAddress = new Uri(baseUrl);
            });

            return services;
        }
    }
}