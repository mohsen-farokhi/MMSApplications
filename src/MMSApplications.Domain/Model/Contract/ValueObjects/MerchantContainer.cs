using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

// https://enterprisecraftsmanship.com/posts/hierarchy-value-objects/
public class MerchantContainer
{
    private MerchantType _type;
    private Name _firstName;
    private Name _lastName;
    private DateTime _birthDate;
    private string _enFirstName;
    private string _enLastName;
    private string _fatherName;
    private string _enFatherName;

    public Merchant Merchant
    {
        get
        {
            switch (_type)
            {
                case MerchantType.Real:
                    return ActualMerchant.Create
                        (_firstName, _lastName, _birthDate, _enFirstName,
                        _enLastName, _fatherName, _enFatherName).Value;

                case MerchantType.Legal:
                    return LegalMerchant.Create
                        (_firstName, _lastName, _enFirstName, _enLastName).Value;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        set
        {
            switch (value)
            {
                case ActualMerchant realMerchant:
                    _firstName = realMerchant.FirstName;
                    _lastName = realMerchant.LastName;
                    _birthDate = realMerchant.BirthDate;
                    _type = MerchantType.Real;
                    break;

                case LegalMerchant legalMerchant:
                    _firstName = legalMerchant.FirstName;
                    _lastName = legalMerchant.LastName;
                    _type = MerchantType.Legal;
                    break;
            }
        }
    }
}

public enum MerchantType
{
    Real = 1,
    Legal = 2
}
