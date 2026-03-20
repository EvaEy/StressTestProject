using Microsoft.Extensions.Options;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StressTestProject.Services
{
    public class FundsConfirmation : IFundsConfirmation
    {
        private readonly IAuthService _authService;
        private readonly ClientSettings _settings;
        private readonly HttpClient _httpClient;
        private readonly JsonSettings _settingsJson;
        private readonly IHelperMethods _helperMethods;

        public FundsConfirmation(IAuthService authService, IOptions<ClientSettings> settings, HttpClient httpClient, IOptions<JsonSettings> settingsJson, IHelperMethods helperMethods)
        {
            _authService = authService;
            _settings = settings.Value;
            _httpClient = httpClient;
            _settingsJson = settingsJson.Value;
            _helperMethods = helperMethods;
        }

        public async Task<FundsRequestResponse> GetFundsConfirmationRequest()
        {
            var clientToken = await _authService.GetClientTokenFundsConfirmAsync();
            var fundsRequest = await _authService.CreateFundsConfirmRequestAsync(clientToken);
            using var request = new HttpRequestMessage(HttpMethod.Get, $"funds-confirmation-requests/{fundsRequest.FundsRequestId}");
            var response = await SendRequest(request, clientToken);

            return await _helperMethods.DeserializeResponse<FundsRequestResponse>(response);
        }

        public async Task<string> DeleteFundsConfirmationRequest()
        {
            var fundsRequest = await _authService.AuthFlowFundsConfirm();
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"funds-confirmation-requests/{fundsRequest.FundRequest.FundsRequestId}");
            var response = await SendRequest(request, fundsRequest.UserAccessToken);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<FundsSubmitResponse> CreateFundsConfirmationSubmission()
        {
            var fundsRequest = await _authService.AuthFlowFundsConfirm();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"funds-confirmations");

            var fundsConfirmSubmit = JsonSerializer.Deserialize<FundsSubmitRequest>(_settingsJson.FundsConfirmSubmit);
            fundsConfirmSubmit.FundsRequestId = fundsRequest.FundRequest.FundsRequestId;

            var response = await SendRequest(request, fundsRequest.UserAccessToken, fundsConfirmSubmit);

            return await _helperMethods.DeserializeResponse<FundsSubmitResponse>(response);

        }

        private async Task<HttpResponseMessage> SendRequest(HttpRequestMessage request, string token, object payload = null)
        {
            request.Headers.Authorization =
               new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.FundsConfirmSubscriptionKey);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            if (payload != null)
            {
                request.Content = JsonContent.Create(payload, options: jsonOptions);
                var signature = await _helperMethods.CreateSignature(payload, jsonOptions);
                request.Headers.Add("x-jws-signature", signature);
            }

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
