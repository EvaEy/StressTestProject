namespace StressTestProject.DTOs
{
    public class ClientSettings
    {
        public string ClientId {  get; set; }
        public string ClientSecret {  get; set; }
        public string AccountsSubscriptionKey {  get; set; }
        public string PaymentsSubscriptionKey {  get; set; }
        public string FundsConfirmSubscriptionKey {  get; set; }
        public string GeneralInfoSubscriptionKey {  get; set; }
        public string AuthorisationEndpoint {  get; set; }
        public string RedirectUri {  get; set; }
        public string UniqueAlphaBankId {  get; set; }
    }
}
