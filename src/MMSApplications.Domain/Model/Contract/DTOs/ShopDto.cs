using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.DTOs;

public class ShopDto
{
    public string Name { get; set; }
    public string EnName { get; set; }
    public string OwnerName { get; set; }
    public string OwnerLastName { get; set; }
    public string? ReceiptName { get; set; }
    public string? Supporter { get; set; }
    public string BusinessLicense { get; set; }
    public short BusinessTypeId { get; set; }
    public short SubBusinessTypeId { get; set; }
    public short ProjectTypeId { get; set; }
    public int? PropertyTypeId { get; set; }
    public int? SuggestedPSPTypeId { get; set; }
    public short GroupId { get; set; }
    public string NationalCode { get; set; }
    public string PostalCode { get; set; }
    public string Address { get; set; }
    public string PhoneNumber1 { get; set; }
    public string PhoneNumber2 { get; set; }
}
