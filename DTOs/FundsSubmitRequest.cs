namespace StressTestProject.DTOs
{
    public class FundsSubmitRequest
    {
        public string FundsRequestId { get; set; }
        public string Reference { get; set; }
        public Amount InstructedAmount { get; set; }
    }
}
