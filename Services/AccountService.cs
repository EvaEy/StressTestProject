using Microsoft.Extensions.Options;
using Microsoft.Playwright;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace StressTestProject.Services
{
    public class AccountService : IAccountService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AccountService> _logger;
        private readonly ClientSettings _settings;
        private readonly IAuthService _authService;
        private readonly IHelperMethods _helperMethods;

        public AccountService(HttpClient httpClient, ILogger<AccountService> logger, IOptions<ClientSettings> options, IAuthService authService, IHelperMethods helperMethods)
        {
            _httpClient = httpClient;
            _logger = logger;
            _settings = options.Value;
            _authService = authService;
            _helperMethods = helperMethods;
        }

        private async Task<T> GetAsync<T>(string url)
        {
            var token = await _authService.AuthFlowAccounts();
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.AccountsSubscriptionKey);

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error {(int)response.StatusCode}: {errorBody}");
            }

            return await _helperMethods.DeserializeResponse<T>(response);
        }

        public Task<List<AccountDetails>> GetAccountDetails()
            => GetAsync<List<AccountDetails>>("details");

        public Task<List<AccountDetails>> GetCards()
            => GetAsync<List<AccountDetails>>("details/cards");

        public Task<List<AccountDetails>> GetDepositAccounts()
            => GetAsync<List<AccountDetails>>("details/deposit");

        public Task<List<Balance>> GetBalances()
            => GetAsync<List<Balance>>("balances");

        public Task<AccountDetails> GetAccountDetailsById(string accountId)
            => GetAsync<AccountDetails>($"{accountId}/details");

        public Task<List<StandingOrder>> GetStandingOrders(string accountId)
            => GetAsync<List<StandingOrder>>($"{accountId}/standing-orders");

        public Task<StandingOrderDetails> GetStandingOrderDetailsById(string accountId, string standingOrderId)
            => GetAsync<StandingOrderDetails>($"{accountId}/standing-orders/{standingOrderId}");

        public Task<List<DirectDebit>> GetDirectDebits(string accountId)
            => GetAsync<List<DirectDebit>>($"{accountId}/direct-debits");

        public Task<DirectDebitDetails> GetDirectDebitDetailsById(string accountId, string directDebitId)
            => GetAsync<DirectDebitDetails>($"{accountId}/direct-debits/{directDebitId}");

        public Task<Balance> GetBalancesByAccountId(string accountId)
            => GetAsync<Balance>($"{accountId}/balances");

        public Task<List<Beneficiary>> GetBeneficiariesByAccountId(string accountId)
            => GetAsync<List<Beneficiary>>($"{accountId}/beneficiaries");

        public Task<List<Transaction>> GetTransactionsByAccountId(string accountId)
            => GetAsync<List<Transaction>>($"{accountId}/transactions");

        public Task<List<Transaction>> GetPendingTranfersByAccountId(string accountId)
            => GetAsync<List<Transaction>>($"{accountId}/pending-transfers");


        public async Task<AccountDetails> GetFirstAccount()
        {
            var accounts = await GetAccountDetails();
            var firstAccount = accounts.FirstOrDefault();

            if (firstAccount == null || string.IsNullOrEmpty(firstAccount.AccountId))
                throw new ApplicationException($"Failed to get first account");

            return firstAccount;
        }

        public async Task<string> GetFirstStandingOrderIdofFirstAccount(string accountId)
        {
            var standingOrders = await GetStandingOrders(accountId);
            var firstOrder = standingOrders.FirstOrDefault();

            if (firstOrder == null || string.IsNullOrEmpty(firstOrder.StandingOrderId))
                throw new ApplicationException($"Failed to get first standing order");

            return firstOrder.StandingOrderId;
        }

        public async Task<string> GetFirstDirectDebitIdofFirstAccount(string accountId)
        {
            var directDebitd = await GetDirectDebits(accountId);
            var firstDebit = directDebitd.FirstOrDefault();

            if (firstDebit == null || string.IsNullOrEmpty(firstDebit.DirectDebitId))
                throw new ApplicationException($"Failed to get first direct debit");

            return firstDebit.DirectDebitId;
        }
    }
}