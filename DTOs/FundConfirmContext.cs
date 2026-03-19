namespace StressTestProject.DTOs
{
    public class FundConfirmContext
    {
        public string ClientToken {  get; set; }
        public FundsRequestResponse FundRequest {  get; set; }
        public string UserAccessToken {  get; set; }
    }
}
