namespace StressTestProject.DTOs
{
    public class DirectDebitDetails
    {
        public string AccountId { get; set; }
        public string DirectDebitId { get; set; }
        public string Name { get; set; }
        public string ProductType { get; set; }
        public string ProductName { get; set; }
        public string Status { get; set; }
        public string DateCreated { get; set; }
        public Amount AmountLimit { get; set; }
    }
}
