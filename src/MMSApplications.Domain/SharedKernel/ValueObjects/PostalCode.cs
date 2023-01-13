using FluentResults;
using Framework.Domain;

namespace MMSApplications.Domain.SharedKernel.ValueObjects;

public class PostalCode : ValueObject
{
    #region Constant(s)
    public const int FixLength = 10;
    #endregion /Constant(s)

    public static Result<PostalCode> Create(string value)
    {
        value = Framework.Core.String.Fix(value);

        if (value is null)
            return Errors.General.ValueIsRequired(nameof(PostalCode));

        if (value.Length != 10)
            return Errors.General.ValueIsInvalid(nameof(PostalCode));

        return new PostalCode(value);
    }

    private PostalCode()
    {
    }

    private PostalCode(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
