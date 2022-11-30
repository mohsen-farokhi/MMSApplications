using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public abstract class Merchant : ValueObject
{
    protected Merchant
        (Name firstName, Name lastName,
        string? enFirstName, string? enLastName)
    {
        FirstName = firstName;
        LastName = lastName;
        EnFirstName = enFirstName;
        EnLastName = enLastName;
    }

    protected Merchant()
    {
    }

    public Name FirstName { get; private set; }
    public Name LastName { get; private set; }
    public string? EnFirstName { get; private set; }
    public string? EnLastName { get; private set; }
    public NationalCode NationalCode { get; set; }
}
