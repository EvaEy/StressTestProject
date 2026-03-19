namespace StressTestProject.DTOs
{
    public class AKP
    {
        public string Id { get; set; } //in documentation is number
        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public bool IsInBranch { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
    }
}
