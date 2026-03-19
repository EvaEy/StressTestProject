using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.Extensions.Caching.Memory;
using StressTestProject.DTOs;
using StressTestProject.Services;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StressTestProject.Interfaces
{
    public interface IAuthService
    {
        Task<string> GetClientTokenAccountsAsync();
        Task<string> GetClientTokenPaymentsAsync(string scope);
        Task<string> GetClientTokenFundsConfirmAsync();
        Task<string> GetClientTokenOpenDataAsync();
        Task<string> CreateAccountRequestAsync(string clientToken);
        Task<FundsRequestResponse> CreateFundsConfirmRequestAsync(string clientToken);
        Task<string> RunConsentFlowAsync(string requestId, string scope);
        Task<AuthTokenResponse> ExchangeCodeAsync(string code);
        Task<string> AuthFlowAccounts();
        Task<PaymentContext> CreateDomesticTransferAsync();
        Task<PaymentContext> CreateInternationalTransferAsync();
        Task<PaymentContext> CreateMassTransferAsync();
        Task<PaymentContext> CreateStandingOrderAsync();
        Task<PaymentContext> AuthorizeDomesticTransferAsync();
        Task<PaymentContext> AuthorizeInternationalTransferAsync();
        Task<PaymentContext> AuthorizeTransferInfoAsync();
        Task<PaymentContext> AuthorizeMassTransferAsync();
        Task<PaymentContext> AuthorizeStandOrderAsync();
        Task<FundConfirmContext> AuthFlowFundsConfirm();
    }
}
