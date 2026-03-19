using StressTestProject.DTOs;

namespace StressTestProject.Interfaces
{
    public interface IFundsConfirmation
    {
        Task<FundsRequestResponse> GetFundsConfirmationRequest();
        Task<string> DeleteFundsConfirmationRequest();
        Task<FundsSubmitResponse> CreateFundsConfirmationSubmission();
    }
}
