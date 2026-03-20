using Microsoft.Extensions.Options;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StressTestProject.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AccountService> _logger;
        private readonly ClientSettings _settings;
        private readonly JsonSettings _settingsJson;
        private readonly IAuthService _authService;
        private readonly IHelperMethods _helperMethods;

        public PaymentService(HttpClient httpClient, ILogger<AccountService> logger, IOptions<ClientSettings> settings, IAuthService authService, IOptions<JsonSettings> settingsJson, IHelperMethods helperMethods)
        {
            _httpClient = httpClient;
            _logger = logger;
            _settings = settings.Value;
            _authService = authService;
            _settingsJson = settingsJson.Value;
            _helperMethods = helperMethods;
        }

        private async Task<TransferRequestResponse> GetransferRequest(string type, Func<Task<PaymentContext>> func)
        {
            var payment = await func();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{type}/{payment.Transfer.TransferRequestId}");
            var response = await SendRequest(request, payment.ClientToken);

            return await _helperMethods.DeserializeResponse<TransferRequestResponse>(response);
        }

        public async Task<TransferRequestResponse> GetDomesticTransferRequest()
            => await GetransferRequest("domestic", () => _authService.CreateDomesticTransferAsync());

        public async Task<TransferRequestResponse> GetInternationalTransferRequest()
            => await GetransferRequest("international", () => _authService.CreateInternationalTransferAsync());

        public async Task<List<Initiation>> GetMassTransferRequest()
        {

            var payment = await _authService.CreateMassTransferAsync();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"mass/{payment.Transfer.MassTransferId}");
            var response = await SendRequest(request, payment.ClientToken);

            return await _helperMethods.DeserializeResponse<List<Initiation>>(response);
        }

        public async Task<TransferRequestResponse> GetStandingOrderRequest()
        {

            var payment = await _authService.CreateStandingOrderAsync();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"standing-orders/{payment.Transfer.StandingOrderRequestId}");

            var response = await SendRequest(request, payment.ClientToken);
            return await _helperMethods.DeserializeResponse<TransferRequestResponse>(response);
        }

        public async Task<List<Transfer>> UpdateMassTransferRequest()
        {
            var payment = await _authService.CreateMassTransferAsync();
            using var request = new HttpRequestMessage(HttpMethod.Put, $"mass/{payment.Transfer.MassTransferId}/transfers");

            var updateMassTransfer = JsonSerializer.Deserialize<List<Initiation>>(_settingsJson.UpdateMassTransfer);
            var response = await SendRequest(request, payment.ClientToken, updateMassTransfer);

            return await _helperMethods.DeserializeResponse<List<Transfer>>(response);
        }

        public async Task<List<Transfer>> DeleteTransferfromMassTransferRequest()
        {
            var payment = await _authService.CreateMassTransferAsync();
            var transferId = GetFirstTransferIdofMassTransferRequest(payment);
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"mass/{payment.Transfer.MassTransferId}/transfers");

            var response = await SendRequest(request, payment.ClientToken, new[] { transferId });

            return await _helperMethods.DeserializeResponse<List<Transfer>>(response);
        }

        public string GetFirstTransferIdofMassTransferRequest(PaymentContext payment)
        {
            return payment.Transfer.TransfersList.FirstOrDefault().Instance.TransferItemId;
        }

        private async Task<string> DeleteTransferRequest(PaymentContext payment, string type, string requestId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"{type}/{requestId}");
            var response = await SendRequest(request, payment.UserAccessToken);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteDomesticTransferRequest(PaymentContext payment)
            => await DeleteTransferRequest(payment, "domestic", payment.Transfer.TransferRequestId);

        public async Task<string> DeleteInternationalTransferRequest(PaymentContext payment)
            => await DeleteTransferRequest(payment, "international", payment.Transfer.TransferRequestId);

        public async Task<string> DeleteMassTransferRequest(PaymentContext payment)
            => await DeleteTransferRequest(payment, "mass", payment.Transfer.MassTransferId);

        public async Task<string> DeleteStandingOrderRequest(PaymentContext payment)
             => await DeleteTransferRequest(payment, "standing-orders", payment.Transfer.StandingOrderRequestId);

        public async Task<PaymentContext> GetDomesticPaymentContext()
        {
            return await _authService.AuthorizeDomesticTransferAsync();
        }

        public async Task<PaymentContext> GetInternationalPaymentContext()
        {
            return await _authService.AuthorizeInternationalTransferAsync();
        }

        public async Task<PaymentContext> GetTransferInfoContext()
        {
            return await _authService.AuthorizeTransferInfoAsync();
        }

        public async Task<PaymentContext> GetMassPaymentContext()
        {
            return await _authService.AuthorizeMassTransferAsync();
        }

        public async Task<PaymentContext> GetStandingOrderContext()
        {
            return await _authService.AuthorizeStandOrderAsync();
        }

        private async Task<TransferSubmitResponse> CreateTransferSubmission(PaymentContext paymentContext, string type, object payload)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{type}/submissions");
            var response = await SendRequest(request, paymentContext.UserAccessToken, payload);

            return await _helperMethods.DeserializeResponse<TransferSubmitResponse>(response);
        }

        public async Task<TransferSubmitResponse> CreateDomesticTransferSubmission(PaymentContext paymentContext)
            => await CreateTransferSubmission(paymentContext, "domestic", paymentContext.Transfer);

        public async Task<TransferSubmitResponse> CreateInternationalTransferSubmission(PaymentContext paymentContext)
            => await CreateTransferSubmission(paymentContext, "international", paymentContext.Transfer);

        public async Task<TransferSubmitResponse> CreateMassTransferSubmission(PaymentContext paymentContext)
        {
            var massPayload = new
            {
                MassTransferId = paymentContext.Transfer.MassTransferId,
                TransfersList = paymentContext.Transfer.TransfersList
                                    .Select(t => t.Instance)
                                    .ToList()
            };

            return await CreateTransferSubmission(paymentContext, "mass", massPayload);
        }

        public async Task<TransferSubmitResponse> CreateStandingOrderSubmission(PaymentContext paymentContext)
        {
            var init = paymentContext.Transfer.Initiation;
            var standingOrderPayload = new
            {
                StandingOrderRequestId = paymentContext.Transfer.StandingOrderRequestId,
                Initiation = new
                {
                    Name = init.Name,
                    Amount = init.Amount,
                    DateStart = init.DateStart,
                    DateStop = init.DateStop,
                    ExecutionPlan = init.ExecutionPlan,
                    CreditorAccount = init.CreditorAccount?.AccountCode,
                    CreditorReason = init.CreditorReason,
                    RemittanceInformation = init.RemittanceInformation,
                    DebtorAccount = init.DebtorAccount
                },
                Risk = paymentContext.Transfer.Risk
            };
            return await CreateTransferSubmission(paymentContext, "standing-orders", standingOrderPayload);
        }

        private async Task<TransferSubmitResponse> GetTransferSubmission(string accessToken, string transferSubmitid, string type)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{type}/submissions/{transferSubmitid}");

            var response = await SendRequest(request, accessToken);

            return await _helperMethods.DeserializeResponse<TransferSubmitResponse>(response);
        }

        public async Task<TransferSubmitResponse> GetDomesticTransferSubmission(string accessToken, string transferSubmitid)
            => await GetTransferSubmission(accessToken, transferSubmitid, "domestic");

        public async Task<TransferSubmitResponse> GetInternationalTransferSubmission(string accessToken, string transferSubmitid)
            => await GetTransferSubmission(accessToken, transferSubmitid, "international");

        public async Task<TransferSubmitResponse> GetMassTransferSubmission(string accessToken, string transferSubmitid)
            => await GetTransferSubmission(accessToken, transferSubmitid, "mass");

        public async Task<TransferSubmitResponse> GetStandingOrderSubmission(string accessToken, string transferSubmitid)
            => await GetTransferSubmission(accessToken, transferSubmitid, "standing-orders");

        private async Task<string> DeleteTransferSubmission(string requestId, string type, string scope)
        {
            var encodedRequestId = _helperMethods.ConvertToBase64(requestId);
            var authCode = await _authService.RunConsentFlowAsync(encodedRequestId, scope);
            var token = await _authService.ExchangeCodeAsync(authCode);
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"{type}/submissions/{encodedRequestId}");

            var response = await SendRequest(request, token.AccessToken);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteDomesticTransferSubmission(string requestId)
            => await DeleteTransferSubmission(requestId, "domestic", "transfer-delete");

        public async Task<string> DeleteInternationalTransferSubmission(string requestId)
            => await DeleteTransferSubmission(requestId, "international", "transfer-delete");


        public async Task<List<Initiation>> GetTransferSubmissionsHistory(string accessToken, string accountId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"account/{accountId}/history");

            var response = await SendRequest(request, accessToken);

            return await _helperMethods.DeserializeResponse<List<Initiation>>(response);
        }


        public async Task<List<Initiation>> GetPaymentHistory(string accessToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"history");

            var response = await SendRequest(request, accessToken);

            return await _helperMethods.DeserializeResponse<List<Initiation>>(response);
        }

        public async Task<string> DeletePaymentHistory(string accessToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"history");
            var response = await SendRequest(request, accessToken);

            return await response.Content.ReadAsStringAsync();
        }

        private async Task<HttpResponseMessage> SendRequest(HttpRequestMessage request, string token, object payload = null)
        {
            request.Headers.Authorization =
               new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _settings.PaymentsSubscriptionKey);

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