using CSharpFunctionalExtensions;
using Framework.Domain;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class Bank : Enumeration
{
    #region Constant(s)
    public const int MaxLength = 50;
    #endregion /Constant(s)

    internal Bank(int value, string name) : base(value, name)
    {
    }

    private Bank()
    {
    }

    public static Bank Ayandeh = new(62, "Ayandeh");
    public static Bank Meli = new(17, "Meli");
    public static Bank Parsian = new(54, "Parsian");
    public static Bank Mellat = new(12, "Mellat");
    public static Bank Saman = new(56, "Saman");

    public static IEnumerable<Bank> List()
    {
        return new[] { Ayandeh, Meli, Parsian, Mellat, Saman };
    }

    public static Bank From(int value)
    {
        var bank = List().SingleOrDefault(s => s.Value == value);

        if (bank is null)
            throw new KeyNotFoundException
                ($"Possible values for Bank: {string.Join(",", List().Select(s => s.Value))}");

        return bank;
    }

}
