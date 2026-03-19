using Microsoft.Playwright;

namespace StressTestProject.Interfaces
{
    public interface IPlaywrightService
    {
        Task<string> RunConsentFlowAsync(string redirectUrl, string scope);
        Task FillTheInputs(IPage page, string scope);
    }
}
