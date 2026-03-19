namespace StressTestProject.DTOs
{
    public class Beneficiary
    {
        public string CustomerNumber { get; set; }
        public string CustomerType { get; set; }
        public string CompanyName { get; set; }
        public string CompanyTitle { get; set; }
        public string LastName { get; set; }
        public string FistName { get; set; }
        public string FatherName { get; set; }
        public string BirthDate { get; set; }
        public string Language { get; set; }
        public string Nationality { get; set; }
        public string Sex { get; set; }
        public TaxInformation TaxInformation { get; set; }
        public Identity Identity { get; set; }
        public List<Contact> Contacts { get; set; }
        public List<Address> Addresses { get; set; }
        public string BussinessActivity { get; set; }
        public string CorpExpirationDate { get; set; }
        public string LegalEntityExpiryDate { get; set; }
        public string InsuranceClearanceExpiryDate { get; set; }
        public string TaxClearanceExpiryDate { get; set; }
    }
}
