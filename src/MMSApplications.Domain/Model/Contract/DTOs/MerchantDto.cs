namespace MMSApplications.Domain.Model.Contract.DTOs
{
    public class MerchantDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? EnFirstName { get; set; }
        public string? EnLastName { get; set; }
        public string NationalCode { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? FatherName { get; set; }
        public string? EnFatherName { get; set; }

        public string? CorporationNationalId { get; set; }
        public string? RegistrationNumber { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? CorporationName { get; set; }
        public string? RegistrationLocation { get; set; }
    }
}
