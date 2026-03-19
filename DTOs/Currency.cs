namespace StressTestProject.DTOs
{
    public class Currency
    {
        public string ISOCode { get; set; } //in documentation is number
        public string Name { get; set; }
        public CurrencyValue BankNote { get; set; }
        public CurrencyValue ForeignExchange { get; set; }
        public CurrencyValue ECB { get; set; }
    }
}
