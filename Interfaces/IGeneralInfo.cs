using StressTestProject.DTOs;

namespace StressTestProject.Interfaces
{
    public interface IGeneralInfo
    {
        Task<List<BankBranch>> GetBankBranches();
        Task<List<ATM>> GetATMs();
        Task<List<AKP>> GetAKPs();
        Task<CurrencyRate> GetRates();
    }
}
