using MMSApplications.Domain.SharedKernel.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

// https://enterprisecraftsmanship.com/posts/hierarchy-value-objects/
public class MerchantContainer
{
    private MerchantType _type;
    private Name _firstName;
    private Name _lastName;
    private DateTime? _birthDate;
    private NationalCode _nationalCode;
    private Name? _enFirstName;
    private Name? _enLastName;
    private Name? _fatherName;
    private Name? _enFatherName;

    public string? _corporationNationalId;
    public string? _registrationNumber;
    public DateTime? _registrationDate;
    public string? _corporationName;
    public string? _registrationLocation;

    [NotMapped]
    public Merchant Merchant
    {
        get
        {
            switch (_type)
            {
                case MerchantType.Actual:
                    return ActualMerchant.Create
                        (_firstName, _lastName, _enFirstName, _enLastName,
                        _nationalCode, _birthDate, _fatherName, _enFatherName).Value;

                case MerchantType.Legal:
                    return LegalMerchant.Create
                        (_firstName, _lastName, _enFirstName, _enLastName,
                        _nationalCode, _birthDate, _fatherName, _enFatherName,
                        _corporationNationalId, _registrationNumber, _registrationDate,
                        _corporationName, _registrationLocation).Value;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        set
        {
            switch (value)
            {
                case ActualMerchant actualMerchant:
                    _firstName = actualMerchant.FirstName;
                    _lastName = actualMerchant.LastName;
                    _birthDate = actualMerchant.BirthDate;
                    _nationalCode = actualMerchant.NationalCode;
                    _enFirstName = actualMerchant.EnFirstName;
                    _enLastName = actualMerchant.EnLastName;
                    _fatherName = actualMerchant.FatherName;
                    _enFatherName = actualMerchant.EnFatherName;
                    _type = MerchantType.Actual;
                    break;

                case LegalMerchant legalMerchant:
                    _firstName = legalMerchant.FirstName;
                    _lastName = legalMerchant.LastName;
                    _birthDate = legalMerchant.BirthDate;
                    _nationalCode = legalMerchant.NationalCode;
                    _enFirstName = legalMerchant.EnFirstName;
                    _enLastName = legalMerchant.EnLastName;
                    _fatherName = legalMerchant.FatherName;
                    _enFatherName = legalMerchant.EnFatherName;

                    _corporationNationalId = legalMerchant.CorporationNationalId;
                    _registrationNumber = legalMerchant.RegistrationNumber;
                    _registrationDate = legalMerchant.RegistrationDate;
                    _corporationName = legalMerchant.CorporationName;
                    _registrationLocation = legalMerchant.RegistrationLocation;
                    _type = MerchantType.Legal;
                    break;
            }
        }
    }
}

public enum MerchantType
{
    Actual = 1,
    Legal = 2
}
