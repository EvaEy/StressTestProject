using System.Text.Json.Serialization;

namespace StressTestProject.DTOs
{
    public class BalanceInfo
    {
        public Amount Amount { get; set; }
        public string TimeStamp { get; set; }
        public string BalanceType { get; set; }
        public string CreditDebitIndicator { get; set; }

        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public double CreditLine { get; set; }

    }
}
