using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using System.Net.Http.Headers;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StressTestProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ClientSettings _settings;
        private readonly JsonSettings _settingsJson;
        private readonly IPlaywrightService _playwrightService;
        private readonly IHelperMethods _helperMethods;

        private readonly IMemoryCache _cache;

        private const string ClientTokenAccountsCacheKey = "ClientTokenAccounts";
        private const string UserTokenAccountsCacheKey = "UserTokenAccounts";
        private const string ClientTokenFundsConfirmCacheKey = "ClientTokenFundsConfirm";
        private const string ClientTokenOpenDataCacheKey = "ClientTokenOpenData";

        public AuthService(HttpClient httpClient, IOptions<ClientSettings> options, IPlaywrightService playwrightService, IMemoryCache cache, IOptions<JsonSettings> optionsJson, IHelperMethods helperMethods)
        {
            _httpClient = httpClient;
            _settings = options.Value;
            _playwrightService = playwrightService;
            _cache = cache;
            _settingsJson = optionsJson.Value;
            _helperMethods = helperMethods;
        }

        private async Task<string> GetClientTokenAsync(string scope, object token, bool shouldcache)
        {
            if (_cache.TryGetValue(token, out AuthTokenResponse cachedToken))
            {
                return cachedToken.AccessToken;
            }

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.ClientSecret}"));

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string,string>("grant_type","client_credentials"),
                new KeyValuePair<string, string>("scope", scope)

            });

            var response = await _httpClient.PostAsync("/sandbox/auth/token", content);
            response.EnsureSuccessStatusCode();

            var tokenResponse = await _helperMethods.DeserializeResponse<AuthTokenResponse>(response);

            if (shouldcache)
            {
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromSeconds(tokenResponse.ExpiresIn - 30) // 30s safety buffer
                };

                _cache.Set(token, tokenResponse, cacheOptions);
            }
            return tokenResponse.AccessToken;
        }

        public async Task<string> GetClientTokenAccountsAsync()
            => await GetClientTokenAsync("account-info-setup", ClientTokenAccountsCacheKey, true);

        public async Task<string> GetClientTokenPaymentsAsync(string scope)
            => await GetClientTokenAsync(scope, scope, false);

        public async Task<string> GetClientTokenFundsConfirmAsync()
            => await GetClientTokenAsync("funds-confirm-setup", ClientTokenFundsConfirmCacheKey, true);

        public async Task<string> GetClientTokenOpenDataAsync()
            => await GetClientTokenAsync("open-data", ClientTokenOpenDataCacheKey, true);

        public async Task<string> CreateAccountRequestAsync(string clientToken)
        {
            using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "api/sandbox/accounts/v1/account-requests");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", clientToken);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.AccountsSubscriptionKey
                );
            request.Headers.Add("x-ab-bank-id", _settings.UniqueAlphaBankId);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var accountRequest = JsonSerializer.Deserialize<AccountRequest>(_settingsJson.AccountsRequest);

            request.Content = JsonContent.Create(accountRequest, options: jsonOptions);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var accountRequestResponse = await _helperMethods.DeserializeResponse<AccountRequestResponse>(response);

            return accountRequestResponse.AccountRequestId;
        }

        private async Task<TransferRequestResponse> CreateSingleTransfer(string clientToken, string type, object transfer)
        {
            using var request = new HttpRequestMessage(
        HttpMethod.Post,
        $"api/sandbox/payments/v1/transfers/{type}");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", clientToken);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.PaymentsSubscriptionKey
                );
            request.Headers.Add("x-ab-bank-id", _settings.UniqueAlphaBankId);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            request.Content = JsonContent.Create(transfer, options: jsonOptions);

            var response = await _httpClient.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error {(int)response.StatusCode}: {errorBody}");
            }

            return await _helperMethods.DeserializeResponse<TransferRequestResponse>(response);
        }

        public async Task<FundsRequestResponse> CreateFundsConfirmRequestAsync(string clientToken)
        {
            using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "api/sandbox/funds-confirmation/v1/funds-confirmation-requests");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", clientToken);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.FundsConfirmSubscriptionKey
                );
            request.Headers.Add("x-ab-bank-id", _settings.UniqueAlphaBankId);

            var fundsConfirmSubmit = JsonSerializer.Deserialize<FundsConfirmationRequest>(_settingsJson.FundsConfirm);
            request.Content = JsonContent.Create(fundsConfirmSubmit);

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error {(int)response.StatusCode}: {errorBody}");
            }

            return await _helperMethods.DeserializeResponse<FundsRequestResponse>(response);
        }

        public async Task<string> RunConsentFlowAsync(string requestId, string scope)
        {
            var redirectUrl =
                _settings.AuthorisationEndpoint +
                $"?client_id={_settings.ClientId}" +
                $"&response_type=code&scope={scope}" +
                $"&redirect_uri={_settings.RedirectUri}" +
            $"&request={requestId}";
            var code = await _playwrightService.RunConsentFlowAsync(redirectUrl, scope);
            return code;
        }

        public async Task<AuthTokenResponse> ExchangeCodeAsync(string code)
        {
            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string,string>("grant_type","authorization_code"),
            new KeyValuePair<string,string>("code", code),
            new KeyValuePair<string,string>("client_id", _settings.ClientId),
            new KeyValuePair<string,string>("client_secret", _settings.ClientSecret),
            new KeyValuePair<string,string>("redirect_uri", _settings.RedirectUri)
        });

            var response = await _httpClient.PostAsync("sandbox/auth/token", content);
            response.EnsureSuccessStatusCode();

            return await _helperMethods.DeserializeResponse<AuthTokenResponse>(response);
        }

        public async Task<string> AuthFlowAccounts()
        {
            if (_cache.TryGetValue(UserTokenAccountsCacheKey, out AuthTokenResponse cached))
                return cached.AccessToken;
            var clientToken = await GetClientTokenAccountsAsync();
            var requestId = await CreateAccountRequestAsync(clientToken);
            var authCode = await RunConsentFlowAsync(requestId, "account-info");
            var userAccessToken = await ExchangeCodeAsync(authCode);

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromSeconds(userAccessToken.ExpiresIn - 30)
            };

            _cache.Set(UserTokenAccountsCacheKey, userAccessToken, cacheOptions);

            return userAccessToken.AccessToken;
        }

        private async Task<PaymentContext> CreateTransferAsync(string type, string scope, object transfer)
        {
            var clientToken = await GetClientTokenPaymentsAsync(scope);

            var transferRequest = await CreateSingleTransfer(clientToken, type, transfer);

            return new PaymentContext
            {
                Transfer = transferRequest,
                ClientToken = clientToken
            };
        }

        public async Task<PaymentContext> CreateDomesticTransferAsync()
        {
            var transfer = JsonSerializer.Deserialize<TransferRequest>(_settingsJson.DomesticTransfer);
            return await CreateTransferAsync("domestic", "transfer-setup", transfer);
        }

        public async Task<PaymentContext> CreateInternationalTransferAsync()
        {
            var transfer = JsonSerializer.Deserialize<TransferRequest>(_settingsJson.InternationalTransfer);
            return await CreateTransferAsync("international", "transfer-setup", transfer);
        }

        public async Task<PaymentContext> CreateMassTransferAsync()
        {
            var transfer = JsonSerializer.Deserialize<MassTransferRequest>(_settingsJson.MassTransfer);
            return await CreateTransferAsync("mass", "mass-transfer-setup", transfer);
        }

        public async Task<PaymentContext> CreateStandingOrderAsync()
        {
            var transfer = JsonSerializer.Deserialize<TransferRequest>(_settingsJson.StandOrder);
            return await CreateTransferAsync("standing-orders", "stand-order-setup", transfer);
        }

        private async Task<PaymentContext> AuthorizeTransferAsync(string scope, Func<Task<PaymentContext>> request)
        {
            var setup = await request();
            var authCode = await RunConsentFlowAsync(
                setup.Transfer.TransferRequestId,
                scope);

            var userToken = await ExchangeCodeAsync(authCode);

            setup.UserAccessToken = userToken.AccessToken;

            return setup;
        }

        public async Task<PaymentContext> AuthorizeDomesticTransferAsync()
            => await AuthorizeTransferAsync("transfer", async () => { return await CreateDomesticTransferAsync(); });

        public async Task<PaymentContext> AuthorizeInternationalTransferAsync()
             => await AuthorizeTransferAsync("transfer", async () => { return await CreateInternationalTransferAsync(); });

        public async Task<PaymentContext> AuthorizeTransferInfoAsync()
              => await AuthorizeTransferAsync("transfer-info", async () => { return await CreateDomesticTransferAsync(); });

        public async Task<PaymentContext> AuthorizeMassTransferAsync()
        {
            var setup = await CreateMassTransferAsync();
            var authCode = await RunConsentFlowAsync(
                setup.Transfer.MassTransferId,
                "mass-transfer");

            var userToken = await ExchangeCodeAsync(authCode);

            setup.UserAccessToken = userToken.AccessToken;

            return setup;
        }

        public async Task<PaymentContext> AuthorizeStandOrderAsync()
        {
            var setup = await CreateStandingOrderAsync();
            var authCode = await RunConsentFlowAsync(
                setup.Transfer.StandingOrderRequestId,
                "stand-order");

            var userToken = await ExchangeCodeAsync(authCode);

            setup.UserAccessToken = userToken.AccessToken;

            return setup;
        }

        public async Task<FundConfirmContext> AuthFlowFundsConfirm()
        {

            var clientToken = await GetClientTokenFundsConfirmAsync();
            var request = await CreateFundsConfirmRequestAsync(clientToken);
            var authCode = await RunConsentFlowAsync(request.FundsRequestId, "funds-confirm");
            var userAccessToken = await ExchangeCodeAsync(authCode);
            return new FundConfirmContext()
            {
                ClientToken = clientToken,
                FundRequest = request,
                UserAccessToken = userAccessToken.AccessToken
            };
        }

    }
}