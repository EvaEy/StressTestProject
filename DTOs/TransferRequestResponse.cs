namespace StressTestProject.DTOs
{
    public class TransferRequestResponse
    {
        public string TransferRequestId { get; set; }
        public string Status { get; set; }
        public string CreationTimestamp { get; set; }
        public Initiation? Initiation { get; set; }
        public Risk? Risk { get; set; }
        public string MassTransferId { get; set; }
        public string CreationDateTime { get; set; }
        public List<Transfer> TransfersList { get; set; }
        public string StandingOrderRequestId { get; set; }
    }
}
