using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ContractNo : ValueObject
{
    #region Constant(s)
    public const string DigitOrDash = @"[\d-]+";
    public const int MinLength = 6;
    public const int MaxLength = 50;
    #endregion /Constant(s)

    internal static Result<ContractNo, Error> Create(string value)
    {
        if (value.Length < MinLength ||
            value.Length > MaxLength ||
            Regex.IsMatch(value, DigitOrDash) == false)
        {
            return Errors.General.ValueIsInvalid(nameof(ContractNo));
        }

        var contract = new ContractNo(value);

        return contract;
    }

    private ContractNo(string value)
    {
        Value = value;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public string Value { get; set; }
}
