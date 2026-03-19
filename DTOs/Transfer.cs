namespace StressTestProject.DTOs
{
    public class Transfer
    {
        public Initiation Instance { get; set; }
        public bool HasError { get; set; }
        public string ErrorDesc { get; set; }
    }
}
