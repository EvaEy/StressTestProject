using StressTestProject.DTOs;
using StressTestProject.Services;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime;
using System.Text;
using System.Text.Json;

namespace StressTestProject.Interfaces
{
    public interface IPaymentService
    {
        Task<TransferRequestResponse> GetDomesticTransferRequest();
        Task<TransferRequestResponse> GetInternationalTransferRequest();
        Task<List<Initiation>> GetMassTransferRequest();
        Task<TransferRequestResponse> GetStandingOrderRequest();
        Task<List<Transfer>> UpdateMassTransferRequest();
        Task<List<Transfer>> DeleteTransferfromMassTransferRequest();
        string GetFirstTransferIdofMassTransferRequest(PaymentContext payment);
        Task<string> DeleteDomesticTransferRequest(PaymentContext payment);
        Task<string> DeleteInternationalTransferRequest(PaymentContext payment);
        Task<string> DeleteMassTransferRequest(PaymentContext payment);
        Task<string> DeleteStandingOrderRequest(PaymentContext payment);
        Task<PaymentContext> GetDomesticPaymentContext();
        Task<PaymentContext> GetInternationalPaymentContext();
        Task<PaymentContext> GetTransferInfoContext();
        Task<PaymentContext> GetMassPaymentContext();
        Task<PaymentContext> GetStandingOrderContext();
        Task<TransferSubmitResponse> CreateDomesticTransferSubmission(PaymentContext paymentContext);
        Task<TransferSubmitResponse> CreateInternationalTransferSubmission(PaymentContext paymentContext);
        Task<TransferSubmitResponse> CreateMassTransferSubmission(PaymentContext paymentContext);
        Task<TransferSubmitResponse> CreateStandingOrderSubmission(PaymentContext paymentContext);
        Task<TransferSubmitResponse> GetDomesticTransferSubmission(string accessToken, string transferSubmitid);
        Task<TransferSubmitResponse> GetInternationalTransferSubmission(string accessToken, string transferSubmitid);
        Task<TransferSubmitResponse> GetMassTransferSubmission(string accessToken, string transferSubmitid);
        Task<TransferSubmitResponse> GetStandingOrderSubmission(string accessToken, string transferSubmitid);
        Task<string> DeleteDomesticTransferSubmission(string requestId);
        Task<string> DeleteInternationalTransferSubmission(string requestId);
        Task<List<Initiation>> GetTransferSubmissionsHistory(string accessToken, string accountId);
        Task<List<Initiation>> GetPaymentHistory(string accessToken);
        Task<string> DeletePaymentHistory(string accessToken);

    }
}
