namespace StressTestProject.DTOs
{
    public class StandingOrder
    {
        public string StandingOrderId { get; set; }
        public string Name { get; set; }
        public Account CreditorAccount { get; set; }
        public string AccountId { get; set; }
        public Amount Amount { get; set; }

    }
}
