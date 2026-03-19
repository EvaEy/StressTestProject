namespace StressTestProject.DTOs
{
    public class AccountRequestResponse
    {
        public string AccountRequestId { get; set; }
        public string Status { get; set; }
        public Risk Risk { get; set; }
        public string CreationDateTime { get; set; }
        public string RequestedProductKeys { get; set; }

    }
}
