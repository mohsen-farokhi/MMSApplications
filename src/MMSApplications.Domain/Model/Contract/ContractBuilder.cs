using CSharpFunctionalExtensions;
using MMSApplications.Domain.Model.Contract.DTOs;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class ContractBuilder
{
    private Result<ContractNo, Error> _contractNo;
    private Result<AccountInfo, Error> _accountInfo;
    private Result<LegalMerchant, Error> _legalMerchant;
    private Result<ActualMerchant, Error> _actualMerchant;
    private Result<Shop, Error> _shop;
    private IList<Error> _errors = new List<Error>();
    private MerchantType _merchantType;
    private readonly IContractRepository _contractRepository;

    public ContractBuilder(IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public ContractBuilder WithContractNo(string value)
    {
        _contractNo = ContractNo.Create
            (value, _contractRepository).Result;

        if (_contractNo.IsFailure)
            _errors.Add(_contractNo.Error);

        return this;
    }

    public ContractBuilder WithAccountInfo(string value)
    {
        _accountInfo = AccountInfo.Create(value);

        if (_accountInfo.IsFailure)
            _errors.Add(_accountInfo.Error);

        return this;
    }

    public ContractBuilder WithLegalMerchant(Action<MerchantDto> dto)
    {
        _merchantType = MerchantType.Legal;

        var legalMerchant = new MerchantDto();
        dto.Invoke(legalMerchant);

        // **************************************************
        var firstName = Name.Create(legalMerchant.FirstName);

        if (firstName.IsFailure)
            _errors.Add(firstName.Error);
        // **************************************************

        // **************************************************
        var lastName = Name.Create(legalMerchant.LastName);

        if (lastName.IsFailure)
            _errors.Add(lastName.Error);
        // **************************************************

        // **************************************************
        var nationalCode = NationalCode.Create(legalMerchant.NationalCode);

        if (nationalCode.IsFailure)
            _errors.Add(nationalCode.Error);
        // **************************************************

        if (_errors.Any() == false)
        {
            _legalMerchant = LegalMerchant.Create
                (firstName.Value, lastName.Value,
                legalMerchant.EnFirstName, legalMerchant.EnLastName,
                nationalCode.Value, legalMerchant.BirthDate,
                legalMerchant.FatherName, legalMerchant.EnFatherName,
                legalMerchant.CorporationNationalId,
                legalMerchant.RegistrationLocation, legalMerchant.RegistrationDate,
                legalMerchant.CorporationName, legalMerchant.RegistrationLocation);

            if (_legalMerchant.IsFailure)
                _errors.Add(_legalMerchant.Error);
        }

        return this;
    }

    public ContractBuilder WithActualMerchant(Action<MerchantDto> dto)
    {
        _merchantType = MerchantType.Actual;

        var actualMerchant = new MerchantDto();
        dto.Invoke(actualMerchant);

        // **************************************************
        var firstName = Name.Create(actualMerchant.FirstName);

        if (firstName.IsFailure)
            _errors.Add(firstName.Error);
        // **************************************************

        // **************************************************
        var lastName = Name.Create(actualMerchant.LastName);

        if (lastName.IsFailure)
            _errors.Add(lastName.Error);
        // **************************************************

        // **************************************************
        var nationalCode = NationalCode.Create(actualMerchant.NationalCode);

        if (nationalCode.IsFailure)
            _errors.Add(nationalCode.Error);
        // **************************************************

        if (_errors.Any() == false)
        {
            _actualMerchant = ActualMerchant.Create
                (firstName.Value, lastName.Value,
                actualMerchant.EnFirstName, actualMerchant.EnLastName,
                nationalCode.Value, actualMerchant.BirthDate,
                actualMerchant.FatherName, actualMerchant.EnFatherName);

            if (_actualMerchant.IsFailure)
                _errors.Add(_actualMerchant.Error);
        }

        return this;
    }

    public ContractBuilder WithShop(Action<ShopDto> dto)
    {
        var shop = new ShopDto();
        dto.Invoke(shop);

        // **************************************************
        var nationalCode = NationalCode.Create(shop.NationalCode);

        if (nationalCode.IsFailure)
            _errors.Add(nationalCode.Error);
        // **************************************************

        // **************************************************
        var postalCode = PostalCode.Create(shop.PostalCode);

        if (postalCode.IsFailure)
            _errors.Add(postalCode.Error);

        var address = Address.Create(postalCode.Value, shop.Address);

        if (address.IsFailure)
            _errors.Add(address.Error);
        // **************************************************

        // **************************************************
        var phoneNumber1 = CellPhoneNumber.Create(shop.PhoneNumber1);

        if (phoneNumber1.IsFailure)
            _errors.Add(phoneNumber1.Error);

        var phoneNumber2 = CellPhoneNumber.Create(shop.PhoneNumber2);

        if (phoneNumber2.IsFailure)
            _errors.Add(phoneNumber2.Error);

        var contactInfo = ContactInfo.Create
            (phoneNumber1.Value, phoneNumber2.Value);
        // **************************************************

        // **************************************************
        var name = Name.Create(shop.Name);

        if (name.IsFailure)
            _errors.Add(name.Error);

        var enName = Name.Create(shop.EnName);

        if (enName.IsFailure)
            _errors.Add(enName.Error);
        // **************************************************

        // **************************************************
        var ownerName = Name.Create(shop.OwnerName);

        if (ownerName.IsFailure)
            _errors.Add(ownerName.Error);

        var ownerLastName = Name.Create(shop.OwnerLastName);

        if (ownerLastName.IsFailure)
            _errors.Add(ownerLastName.Error);
        // **************************************************

        if (_errors.Any() == false)
        {
            _shop = Shop.Create
                (shop.BusinessLicense, nationalCode.Value,
                address.Value, contactInfo.Value, name.Value, enName.Value,
                shop.BusinessTypeId, shop.SubBusinessTypeId,
                ownerName.Value, ownerLastName.Value, shop.ReceiptName,
                shop.PropertyTypeId, shop.SuggestedPSPTypeId,
                shop.ProjectTypeId, shop.GroupId, shop.Supporter);

            if (_shop.IsFailure)
                _errors.Add(_shop.Error);
        }

        return this;
    }

    public Result<Contract, Error[]> BuildOfDraft()
    {
        if (_errors.Any())
            return _errors.ToArray();

        if (_merchantType == MerchantType.Legal)
        {
            var contract = Contract.Create
                (_legalMerchant.Value, _accountInfo.Value,
                _contractNo.Value, _shop.Value);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
        else
        {
            var contract = Contract.Create
                (_actualMerchant.Value, _accountInfo.Value,
                _contractNo.Value, _shop.Value);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
    }

    public Result<Contract, Error[]> BuildOfComplete()
    {
        if (_errors.Any())
            return _errors.ToArray();

        if (_merchantType == MerchantType.Legal)
        {
            var contract = Contract.Complete
                (_legalMerchant.Value, _accountInfo.Value,
                _contractNo.Value, _shop.Value);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
        else
        {
            var contract = Contract.Complete
                (_actualMerchant.Value, _accountInfo.Value,
                _contractNo.Value, _shop.Value);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
    }
}
