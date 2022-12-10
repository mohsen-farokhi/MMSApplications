using CSharpFunctionalExtensions;
using MMSApplications.Domain.Services;
using System.Text.RegularExpressions;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ContractNo : ValueObject
{
    #region Constant(s)
    public const string DigitOrDash = @"[\d-]+";
    public const int MinLength = 6;
    public const int MaxLength = 50;
    #endregion /Constant(s)

    internal static async Task<Result<ContractNo, Error>> Create
        (string value, IContractRepository contractRepository)
    {
        if (value.Length < MinLength ||
            value.Length > MaxLength ||
            Regex.IsMatch(value, DigitOrDash) == false)
        {
            return Errors.General.ValueIsInvalid(nameof(ContractNo));
        }

        var contract = new ContractNo(value);

        if (await contractRepository.HasContractNo(contract))
            return Errors.Contract.ContractNoWasDuplicated();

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
