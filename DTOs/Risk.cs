namespace StressTestProject.DTOs
{
    public class Risk
    {
        public string? PaymentContextCode { get; set; }
        public string? MerchantCategoryCode { get; set; }
        public string? MerchantCustomerIdentification { get; set; }
        public DeliveryAddress? DeliveryAddress { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
        public string? PostCode { get; set; }
        public List<string>? CountrySubDivision { get; set; }
    }
}
