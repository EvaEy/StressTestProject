namespace StressTestProject.DTOs
{
    public class CurrencyRate
    {
        public string ExchangeRatesDate { get; set; }
        public string ECBRatesDate { get; set; }
        public List<Currency> Currencies { get; set; }
    }
}
