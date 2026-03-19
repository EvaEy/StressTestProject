namespace StressTestProject.DTOs
{
    public class TransferSubmitResponse
    {
        public string TransferSubmissionId { get; set; }
        public string TransferRequestId { get; set; }
        public string Status { get; set; }
        public string CreationDateTime { get; set; }
        public string ExecutionDate { get; set; }
        public string MassTransferSubmissionId { get; set; }
        public string MassTransferId { get; set; }
        public string StandingOrderRequestId { get; set; }
        public string StandingOrderId { get; set; }

    }
}

