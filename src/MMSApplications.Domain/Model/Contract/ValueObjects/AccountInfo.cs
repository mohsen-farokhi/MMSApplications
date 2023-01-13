using FluentResults;
using Framework.Domain;
using MMSApplications.Domain.Services;
using System.Text.RegularExpressions;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class AccountInfo : ValueObject
{
    #region Constant(s)
    public const int MaxLength = 30;
    public const string AccountRegularExpression = @"^(?=.{13}$)[0-9]*$";
    public const string IBanRegularExpression = @"^(?=.{24}$)[0-9]*$";
    #endregion /Constant(s)

    public static Result<AccountInfo> Create(string value)
    {
        value = Framework.Core.String.Fix(value);

        if (value is null || Regex.IsMatch(value, AccountRegularExpression) == false)
            return Errors.General.ValueIsInvalid(nameof(AccountInfo));

        try
        {
            value = IbanConvertor.ConvertAccountToIban(long.Parse(value), AccountType.Sepordeh);
        }
        catch
        {
            return Errors.General.ValueIsInvalid(nameof(AccountInfo));
        }

        if (Regex.IsMatch(value, IBanRegularExpression) == false)
            return Errors.General.ValueIsInvalid(nameof(AccountInfo));

        var bank = Bank.From(int.Parse(value.Substring(3, 2)));

        return new AccountInfo(value, bank.Value);
    }

    private AccountInfo(string iban, int bankId)
    {
        Iban = iban;
        Bank = Bank.From(bankId);
    }

    private AccountInfo()
    {
    }

    public string Iban { get; private set; }

    public Bank Bank { get; private set; }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Iban;
        yield return Bank;
    }
}
