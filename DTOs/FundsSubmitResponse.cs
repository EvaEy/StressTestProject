namespace StressTestProject.DTOs
{
    public class FundsSubmitResponse
    {
        public string FundsRequestId {  get; set; }
        public string FundsConfirmationId {  get; set; }
        public bool FundsAvailable {  get; set; }
        public string Reference {  get; set; }
        public Amount InstructedAmount {  get; set; }
    }
}
