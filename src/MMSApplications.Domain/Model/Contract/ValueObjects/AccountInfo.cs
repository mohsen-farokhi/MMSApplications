using CSharpFunctionalExtensions;
using Framework.Core;
using System.Text.RegularExpressions;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class AccountInfo : ValueObject
{
    #region Constant(s)
    public const int MaxLength = 200;
    public const string AccountRegularExpression = @"^(?=.{13}$)[0-9]*$";
    public const string IBanRegularExpression = @"^(?=.{24}$)[0-9]*$";
    #endregion /Constant(s)

    public static Result<AccountInfo> Create(string value)
    {
        value = Framework.Core.String.Fix(value);

        if (value is null ||
            Regex.IsMatch(value, AccountRegularExpression) == false)
        {
            return Result.Failure<AccountInfo>("Value is invalid");
        }

        try
        {
            value = IbanConvertor.ConvertAccountToIban(long.Parse(value), AccountType.Sepordeh);
        }
        catch
        {
            return Result.Failure<AccountInfo>("account is not correct");
        }

        if (Regex.IsMatch(value, IBanRegularExpression) == false)
            return Result.Failure<AccountInfo>("iban format is not correct");

        var bank = Bank.From(int.Parse(value.Substring(3, 2)));

        return new AccountInfo(value, bank);
    }

    private AccountInfo(string iban, Bank bank)
    {
        Iban = iban;
        Bank = bank;
    }

    public string Iban { get; private set; }
    public Bank Bank { get; private set; }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Iban;
        yield return Bank;
    }
}
