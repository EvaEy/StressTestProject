using StressTestProject.DTOs;

namespace StressTestProject.Interfaces
{
    public interface IAccountService
    {
        Task<List<AccountDetails>> GetAccountDetails();
        Task<List<AccountDetails>> GetCards();
        Task<List<AccountDetails>> GetDepositAccounts();
        Task<List<Balance>> GetBalances();
        Task<AccountDetails> GetAccountDetailsById(string accountId);
        Task<List<StandingOrder>> GetStandingOrders(string accountId);
        Task<StandingOrderDetails> GetStandingOrderDetailsById(string accountId, string standingOrderId);
        Task<List<DirectDebit>> GetDirectDebits(string accountId);
        Task<DirectDebitDetails> GetDirectDebitDetailsById(string accountId, string directDebitId);
        Task<Balance> GetBalancesByAccountId(string accountId);
        Task<List<Beneficiary>> GetBeneficiariesByAccountId(string accountId);
        Task<List<Transaction>> GetTransactionsByAccountId(string accountId);
        Task<List<Transaction>> GetPendingTranfersByAccountId(string accountId);
        Task<AccountDetails> GetFirstAccount();
        Task<string> GetFirstStandingOrderIdofFirstAccount(string accountId);
        Task<string> GetFirstDirectDebitIdofFirstAccount(string accountId);
   
    }
}
