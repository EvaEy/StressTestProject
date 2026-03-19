using Microsoft.Extensions.Options;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StressTestProject.Services
{
    public class GeneralInfo : IGeneralInfo
    {
        private readonly IAuthService _authService;
        private readonly ClientSettings _settings;
        private readonly HttpClient _httpClient;
        private readonly IHelperMethods _helperMethods;

        public GeneralInfo(IAuthService authService, IOptions<ClientSettings> settings, HttpClient httpClient, IHelperMethods helperMethods)
        {
            _authService = authService;
            _settings = settings.Value;
            _httpClient = httpClient;
            _helperMethods = helperMethods;
        }

        public async Task<List<BankBranch>> GetBankBranches()
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"branches");
            var response = await SendRequest(request);

            return await _helperMethods.DeserializeResponse<List<BankBranch>>(response);
        }

        public async Task<List<ATM>> GetATMs()
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"atms");
            var response = await SendRequest(request);

            return await _helperMethods.DeserializeResponse<List<ATM>>(response);
        }

        public async Task<List<AKP>> GetAKPs()
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"akps");
            var response = await SendRequest(request);

            return await _helperMethods.DeserializeResponse<List<AKP>>(response);
        }

        public async Task<CurrencyRate> GetRates()
        {

            using var request = new HttpRequestMessage(HttpMethod.Get, $"rates");
            var response = await SendRequest(request);

            return await _helperMethods.DeserializeResponse<CurrencyRate>(response);
        }

        private async Task<HttpResponseMessage> SendRequest(HttpRequestMessage request)
        {
            var clientToken = await _authService.GetClientTokenOpenDataAsync();

            request.Headers.Authorization =
               new AuthenticationHeaderValue("Bearer", clientToken);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.GeneralInfoSubscriptionKey);

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error {(int)response.StatusCode}: {errorBody}");
            }
            return response;

        }
    }
}
