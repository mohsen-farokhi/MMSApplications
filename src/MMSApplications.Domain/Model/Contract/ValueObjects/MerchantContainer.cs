using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

// https://enterprisecraftsmanship.com/posts/hierarchy-value-objects/
public class MerchantContainer
{
    private MerchantType _type;
    private CellPhoneNumber _cellPhoneNumber;
    private string _firstName;
    private string _lastName;
    private DateTime _birthDate;

    public Merchant Merchant
    {
        get
        {
            switch (_type)
            {
                case MerchantType.Real:
                    return RealMerchant.Create
                        (_firstName, _lastName, _cellPhoneNumber, _birthDate).Value;

                case MerchantType.Legal:
                    return LegalMerchant.Create
                        (_firstName, _lastName, _cellPhoneNumber).Value;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        set
        {
            switch (value)
            {
                case RealMerchant realMerchant:
                    _firstName = realMerchant.FirstName;
                    _lastName = realMerchant.LastName;
                    _cellPhoneNumber = realMerchant.CellPhoneNumber;
                    _birthDate = realMerchant.BirthDate;
                    _type = MerchantType.Real;
                    break;

                case LegalMerchant legalMerchant:
                    _firstName = legalMerchant.FirstName;
                    _lastName = legalMerchant.LastName;
                    _cellPhoneNumber = legalMerchant.CellPhoneNumber;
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
