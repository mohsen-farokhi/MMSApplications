using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ContactInfo : ValueObject
{
    internal static Result<ContactInfo, Error> Create
        (CellPhoneNumber phoneNumber1, CellPhoneNumber phoneNumber2)
    {
        if (phoneNumber1 is null)
            return Errors.General.ValueIsRequired(nameof(phoneNumber1));

        if (phoneNumber2 is null)
            return Errors.General.ValueIsRequired(nameof(phoneNumber2));

        return new ContactInfo(phoneNumber1, phoneNumber2);
    }

    private ContactInfo()
    {
    }

    private ContactInfo
        (CellPhoneNumber phoneNumber1, CellPhoneNumber phoneNumber2)
    {
        PhoneNumber1 = phoneNumber1;
        PhoneNumber2 = phoneNumber2;
    }

    public CellPhoneNumber PhoneNumber1 { get; set; }
    public CellPhoneNumber PhoneNumber2 { get; set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return PhoneNumber1;
        yield return PhoneNumber2;
    }
}
