namespace StressTestProject.DTOs
{
    public class StandingOrderDetails
    {
        public string StandingOrderId {  get; set; }
        public string Name {  get; set; }
        public Account CreditorAccount {  get; set; }
        public string AccountId {  get; set; }
        public string Status {  get; set; }
        public string DateCreated {  get; set; }
        public string DateStart {  get; set; }
        public string DateStop {  get; set; }
        public string NumberOfOccurences {  get; set; }
        public Amount Amount {  get; set; }
        public string CreditorReason {  get; set; }
        public ExecutionPlan ExecutionPlan {  get; set; }
        public Execution PreviousExecution {  get; set; }
        public Execution NextExecution {  get; set; }
        
    }
}
