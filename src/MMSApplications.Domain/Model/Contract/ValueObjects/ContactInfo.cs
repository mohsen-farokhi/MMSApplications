using FluentResults;
using Framework.Domain;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ContactInfo : ValueObject
{
    internal static Result<ContactInfo> Create
        (CellPhoneNumber phoneNumber)
    {
        if (phoneNumber is null)
            return Errors.General.ValueIsRequired(nameof(phoneNumber));

        return new ContactInfo(phoneNumber);
    }

    private ContactInfo()
    {
    }

    private ContactInfo
        (CellPhoneNumber phoneNumber)
    {
        PhoneNumber = phoneNumber;
    }

    public CellPhoneNumber PhoneNumber { get; private set; }
    public bool IsVerify { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return PhoneNumber;
    }

    public void VerifyCellPhoneNumber()
    {
        IsVerify = true;
    }
}
