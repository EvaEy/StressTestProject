using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StressTestProject.Interfaces;
using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc; 
using Microsoft.Extensions.Options; 
using Microsoft.Playwright; 
using StressTestProject.DTOs; 
using StressTestProject.Interfaces; 
using System; using System.Runtime;
using System.Linq; 

namespace StressTestProject.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase {
        private readonly IAccountService _accountService;
        private readonly IAuthService _authService;

        public AccountsController(IAccountService accountService, IOptions<ClientSettings> options, IAuthService authService) {
            _accountService = accountService;
            _authService = authService;
        } 
        
        [HttpPost("AuthFlow")]
        public async Task<IActionResult> AuthFlow() 
        {
            var accessToken = await _authService.AuthFlowAccounts();
            return Ok(accessToken); 
        }
        
        [HttpGet("GetAccountDetails")]
        public async Task<IActionResult> GetAccountDetails()
        { 
            var accountDetails = await _accountService.GetAccountDetails(); 
            return Ok(accountDetails); 
        } 
        [HttpGet("GetCards")]
        public async Task<IActionResult> GetCards() {
            var cards = await _accountService.GetCards();
            return Ok(cards); 
        } 
        [HttpGet("GetDepositAccounts")]
        public async Task<IActionResult> GetDepositAccounts() {
            var depositAccounts = await _accountService.GetDepositAccounts();
            return Ok(depositAccounts); 
        } 
        [HttpGet("GetBalances")] 
        public async Task<IActionResult> GetBalances() 
        { 
            var balances = await _accountService.GetBalances(); 
            return Ok(balances);
        } 
        [HttpGet("GetAccountDetailsById")] 
        public async Task<IActionResult> GetAccountDetailsById() { 
            var account = await _accountService.GetFirstAccount();
            var accountDetailsById = await _accountService.GetAccountDetailsById(account.AccountId);
            return Ok(accountDetailsById);

        } [HttpGet("GetStandingOrdersByAccountId")]
        public async Task<IActionResult> GetStandingOrdersByAccountId() 
        {
            var account = await _accountService.GetFirstAccount();
            var standingOrdersByAccountId = await _accountService.GetStandingOrders(account.AccountId);
            return Ok(standingOrdersByAccountId);
        } 
        
        [HttpGet("GetStandingOrderDetailsById")] 
        public async Task<IActionResult> GetStandingOrderDetailsById() 
        {
            var account = await _accountService.GetFirstAccount();
            var orderId = await _accountService.GetFirstStandingOrderIdofFirstAccount(account.AccountId);
            var standingOrderDetails = await _accountService.GetStandingOrderDetailsById(account.AccountId, orderId);
            return Ok(standingOrderDetails);
        }
        [HttpGet("GetDirectDebits")] 
        public async Task<IActionResult> GetDirectDebits() {
            var account = await _accountService.GetFirstAccount();
            var directDebits = await _accountService.GetDirectDebits(account.AccountId);
            return Ok(directDebits);
        }
        [HttpGet("GetDirectDebitDetailsById")] 
        public async Task<IActionResult> GetDirectDebitDetailsById() {
            var account = await _accountService.GetFirstAccount();
            var directDebitId = await _accountService.GetFirstDirectDebitIdofFirstAccount(account.AccountId); 
            var directDebitDetails = await _accountService.GetDirectDebitDetailsById(account.AccountId, directDebitId); 
            return Ok(directDebitDetails);
        }
        [HttpGet("GetBalancesByAccountId")] 
        public async Task<IActionResult> GetBalancesByAccountId() {
            var account = await _accountService.GetFirstAccount(); 
            var balances = await _accountService.GetBalancesByAccountId(account.AccountId); 
            return Ok(balances);
        }
        [HttpGet("GetBeneficiariesByAccountId")] 
        public async Task<IActionResult> GetBeneficiariesByAccountId() {
            var account = await _accountService.GetFirstAccount();
            var beneficiaries = await _accountService.GetBeneficiariesByAccountId(account.AccountId); 
            return Ok(beneficiaries); 
        } 
        [HttpGet("GetTransactionsByAccountId")] 
        public async Task<IActionResult> GetTransactionsByAccountId() {
            var account = await _accountService.GetFirstAccount();
            var transactions = await _accountService.GetTransactionsByAccountId(account.AccountId);
            return Ok(transactions);
        } 
        [HttpGet("GetPendingTranfersByAccountId")] 
        public async Task<IActionResult> GetPendingTranfersByAccountId() 
        {            
            var account = await _accountService.GetFirstAccount(); 
            var pendingTransfres = await _accountService.GetPendingTranfersByAccountId(account.AccountId); 
            return Ok(pendingTransfres);
        } 
    } 
}