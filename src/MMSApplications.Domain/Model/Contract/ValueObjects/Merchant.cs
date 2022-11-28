using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public abstract class Merchant : ValueObject
{
    #region Constant(s)
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;
    #endregion /Constant(s)

    protected Merchant
        (string firstName, string lastName, CellPhoneNumber cellPhoneNumber)
    {
        CellPhoneNumber = cellPhoneNumber;
        FirstName = firstName;
        LastName = lastName;
    }

    protected Merchant()
    {
    }

    public CellPhoneNumber CellPhoneNumber { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
}
