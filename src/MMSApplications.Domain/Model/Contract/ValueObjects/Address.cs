using FluentResults;
using Framework.Domain;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class Address : ValueObject
{
    #region Constant(s)
    public const int MaxLength = 200;
    #endregion /Constant(s)

    internal static Result<Address> Create
        (PostalCode postalCode, string value)
    {
        if (postalCode is null)
            return Errors.General.ValueIsRequired(nameof(postalCode));

        value = Framework.Core.String.Fix(value);

        if (value is null)
            return Errors.General.ValueIsRequired(nameof(Address));

        if (value.Length > MaxLength)
            return Errors.General.InvalidMaxLength(value, MaxLength);

        return new Address(postalCode, value);
    }

    private Address(PostalCode postalCode, string value)
    {
        PostalCode = postalCode;
        Value = value;
    }

    private Address()
    {
    }

    public PostalCode PostalCode { get; set; }
    public string Value { get; set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return PostalCode;
        yield return Value;
    }
}
