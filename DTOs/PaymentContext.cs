namespace StressTestProject.DTOs
{
    public class PaymentContext
    {
        public string ClientToken { get; set; }
        public string UserAccessToken { get; set; }
        public TransferRequestResponse Transfer { get; set; }
    }
}
