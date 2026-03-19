namespace StressTestProject.DTOs
{
    public class FundsConfirmationRequest
    {
        public Account DebtorAccount { get; set; }
        public string ExpirationDateTime { get; set; }
    }
}
