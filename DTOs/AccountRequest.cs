namespace StressTestProject.DTOs
{
    public class AccountRequest
    {
        public string AccountRequestId { get; set; }
        public string CreationDateTime { get; set; }
        public Risk Risk { get; set; }
        public string Status { get; set; }
        public List<AccountDetails> ProductIdentifiers { get; set; }

    }
}
