namespace StressTestProject.DTOs
{
    public class Transaction
    {
        public string AccountId { get; set; }
        public Amount Amount { get; set; }
        public string CreditDebitIndicator { get; set; }
        public string BookingDateTime { get; set; }
        public string TransactionId { get; set; }
        public string Scheme { get; set; }
        public string OriginatorAccount { get; set; }
        public string EndToEndIdentification { get; set; }
        public string InstructionIdentification { get; set; }
        public string ValueDateTime { get; set; }
        public string TransactionInformation { get; set; }
        public MerchantDetails MerchantDetails { get; set; }

    }
}
