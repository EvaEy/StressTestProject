namespace StressTestProject.DTOs
{
    public class AccountDetails
    {
        public string AccountId { get; set; }
        public string AccountCode { get; set; }
        public string Scheme { get; set; }
        public string ProductTypeCode { get; set; }
        public string CategoryCode { get; set; }
        public bool AllowDebit { get; set; }
        public bool AllowCredit { get; set; }
        public bool AllowQuery { get; set; }
        public string Currency { get; set; }
        public string Alias { get; set; }
        public string ProductTypeName { get; set; }
        public string CategoryName { get; set; }

    }
}

