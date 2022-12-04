using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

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
    }
}
