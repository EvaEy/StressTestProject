using Microsoft.AspNetCore.Mvc;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;

namespace StressTestProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IPaymentService _paymentService;

        public PaymentsController(IAccountService accountService, IPaymentService paymentService)
        {
            _accountService = accountService;
            _paymentService = paymentService;
        }

        [HttpGet("GetDomesticTransferRequest")]
        public async Task<IActionResult> GetDomesticTransferRequest()
        {
            var transferRequest = await _paymentService.GetDomesticTransferRequest();
            return Ok(transferRequest);
        }

        [HttpDelete("DeleteDomesticTransferRequest")]
        public async Task<IActionResult> DeleteDomesticTransferRequest()
        {
            var paymentContext = await _paymentService.GetDomesticPaymentContext();
            var response = await _paymentService.DeleteDomesticTransferRequest(paymentContext);
            return Ok(response);
        }

        [HttpPost("CreateDomesticTransferSubmission")]
        public async Task<IActionResult> CreateDomesticTransferSubmission()
        {
            var paymentContext = await _paymentService.GetDomesticPaymentContext();
            var transferSubmit = await _paymentService.CreateDomesticTransferSubmission(paymentContext);
            return Ok(transferSubmit);
        }

        [HttpGet("GetDomesticTransferSubmission")]
        public async Task<IActionResult> GetDomesticTransferSubmission()
        {
            var paymentContext = await _paymentService.GetDomesticPaymentContext();
            var transferSubmit = await _paymentService.CreateDomesticTransferSubmission(paymentContext);
            var transfer = await _paymentService.GetDomesticTransferSubmission(paymentContext.ClientToken, transferSubmit.TransferSubmissionId);
            return Ok(transfer);
        }

        [HttpDelete("DeleteDomesticTransferSubmission")]
        public async Task<IActionResult> DeleteDomesticTransferSubmission()
        {
            var paymentContext = await _paymentService.GetDomesticPaymentContext();
            var transferSubmit = await _paymentService.CreateDomesticTransferSubmission(paymentContext);
            var account = await _accountService.GetFirstAccount();
            var pendingTransfres = await _accountService.GetPendingTranfersByAccountId(account.AccountId);
            var transactionId = pendingTransfres.Where(p => p.EndToEndIdentification.Equals(paymentContext.Transfer.Initiation.EndToEndIdentification)).FirstOrDefault().TransactionId;
            var response = await _paymentService.DeleteDomesticTransferSubmission(transactionId);
            return Ok(response);
        }

        [HttpGet("GetInternationalTransferRequest")]
        public async Task<IActionResult> GetInternationalTransferRequest()
        {
            var transferRequest = await _paymentService.GetInternationalTransferRequest();
            return Ok(transferRequest);
        }

        [HttpDelete("DeleteInternationalTransferRequest")]
        public async Task<IActionResult> DeleteInternationalTransferRequest()
        {
            var paymentContext = await _paymentService.GetInternationalPaymentContext();
            var response = await _paymentService.DeleteInternationalTransferRequest(paymentContext);
            return Ok(response);
        }

        [HttpPost("CreateInternationalTransferSubmission")]
        public async Task<IActionResult> CreateInternationalTransferSubmission()
        {
            var paymentContext = await _paymentService.GetInternationalPaymentContext();
            var transferSubmit = await _paymentService.CreateInternationalTransferSubmission(paymentContext);
            return Ok(transferSubmit);

        }

        [HttpGet("GetInternationalTransferSubmission")]
        public async Task<IActionResult> GetInternationalTransferSubmission()
        {
            var paymentContext = await _paymentService.GetInternationalPaymentContext();
            var transferSubmit = await _paymentService.CreateInternationalTransferSubmission(paymentContext);
            var transfer = await _paymentService.GetInternationalTransferSubmission(paymentContext.ClientToken, transferSubmit.TransferSubmissionId);
            return Ok(transfer);
        }

        [HttpDelete("DeleteInternationalTransferSubmission")]
        public async Task<IActionResult> DeleteInternationalTransferSubmission()
        {
            var paymentContext = await _paymentService.GetInternationalPaymentContext();
            var transferSubmit = await _paymentService.CreateInternationalTransferSubmission(paymentContext);
            var account = await _accountService.GetFirstAccount();
            var pendingTransfres = await _accountService.GetPendingTranfersByAccountId(account.AccountId);
            var transactionId = pendingTransfres.Where(p => p.EndToEndIdentification.Equals(paymentContext.Transfer.Initiation.EndToEndIdentification)).FirstOrDefault().TransactionId;
            var response = await _paymentService.DeleteInternationalTransferSubmission(transactionId);
            return Ok(response);

        }

        [HttpGet("GetTransferSubmissionsHistory")]
        public async Task<IActionResult> GetTransferSubmissionsHistory()
        {
            var account = await _accountService.GetFirstAccount();
            var infoContext = await _paymentService.GetTransferInfoContext();
            var transferSubmitHistory = await _paymentService.GetTransferSubmissionsHistory(infoContext.UserAccessToken, account.AccountId);
            return Ok(transferSubmitHistory);
        }

        [HttpGet("GetPaymentHistory")]
        public async Task<IActionResult> GetPaymentHistory()
        {
            var infoContext = await _paymentService.GetTransferInfoContext();
            var transferSubmitHistory = await _paymentService.GetPaymentHistory(infoContext.UserAccessToken);
            return Ok(transferSubmitHistory);

        }

        [HttpDelete("DeletePaymentHistory")]
        public async Task<IActionResult> DeletePaymentHistory()
        {
            var infoContext = await _paymentService.GetTransferInfoContext();
            var response = await _paymentService.DeletePaymentHistory(infoContext.UserAccessToken);
            return Ok(response);
        }

        [HttpGet("GetMassTransferRequest")]
        public async Task<IActionResult> GetMassTransferRequest()
        {
            var transferRequest = await _paymentService.GetMassTransferRequest();
            return Ok(transferRequest);
        }

        [HttpDelete("DeleteMassTransferRequest")]
        public async Task<IActionResult> DeleteMassTransferRequest()
        {
            var paymentContext = await _paymentService.GetMassPaymentContext();
            var response = await _paymentService.DeleteMassTransferRequest(paymentContext);
            return Ok(response);
        }

        [HttpPut("UpdateMassTransferRequest")]
        public async Task<IActionResult> UpdateMassTransferRequest()
        {
            var transfers = await _paymentService.UpdateMassTransferRequest();
            return Ok(transfers);
        }

        [HttpDelete("DeleteTransferfromMassTransferRequest")]
        public async Task<IActionResult> DeleteTransferfromMassTransferRequest()
        {
            var transfers = await _paymentService.DeleteTransferfromMassTransferRequest();
            return Ok(transfers);
        }

        [HttpPost("CreateMassTransferSubmission")]
        public async Task<IActionResult> CreateMassTransferSubmission()
        {
            var paymentContext = await _paymentService.GetMassPaymentContext();
            var transferSubmit = await _paymentService.CreateMassTransferSubmission(paymentContext);
            return Ok(transferSubmit);
        }

        [HttpGet("GetMassTransferSubmission")]
        public async Task<IActionResult> GetMassTransferSubmission()
        {
            var paymentContext = await _paymentService.GetMassPaymentContext();
            var transferSubmit = await _paymentService.CreateMassTransferSubmission(paymentContext);
            var transfer = await _paymentService.GetMassTransferSubmission(paymentContext.ClientToken, transferSubmit.MassTransferSubmissionId);
            return Ok(transfer);
        }

        [HttpPost("CreateStandingOrderSubmission")]
        public async Task<IActionResult> CreateStandingOrderSubmission()
        {
            var paymentContext = await _paymentService.GetStandingOrderContext();
            var transferSubmit = await _paymentService.CreateStandingOrderSubmission(paymentContext);
            return Ok(transferSubmit);
        }

        [HttpGet("GetStandingOrderRequest")]
        public async Task<IActionResult> GetStandingOrderRequest()
        {
            var standingOrderRec = await _paymentService.GetStandingOrderRequest();
            return Ok(standingOrderRec);
        }

        [HttpDelete("DeleteStandingOrderRequest")]
        public async Task<IActionResult> DeleteStandingOrderRequest()
        {
            var paymentContext = await _paymentService.GetStandingOrderContext();
            var response = await _paymentService.DeleteStandingOrderRequest(paymentContext);
            return Ok(response);
        }

        [HttpGet("GetStandingOrderSubmission")]
        public async Task<IActionResult> GetStandingOrderSubmission() //in documentation says StandingOrderId but the correct is StandingOrderRequestId
        {
            var paymentContext = await _paymentService.GetStandingOrderContext();
            var transferSubmit = await _paymentService.CreateStandingOrderSubmission(paymentContext);
            var transfer = await _paymentService.GetStandingOrderSubmission(paymentContext.ClientToken, paymentContext.Transfer.StandingOrderRequestId);
            return Ok(transfer);
        }

    }
}
