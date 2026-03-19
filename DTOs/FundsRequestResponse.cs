namespace StressTestProject.DTOs
{
    public class FundsRequestResponse
    {
        public string FundsRequestId { get; set; }
        public string CreationDateTime { get; set; }
        public string Status { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string ExpirationDateTime { get; set; }
        public Account DebtorAccount { get; set; }
    }
}


