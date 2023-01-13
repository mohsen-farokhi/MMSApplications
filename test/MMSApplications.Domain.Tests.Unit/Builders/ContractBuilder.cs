using FluentResults;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.Services;
using Moq;

namespace MMSApplications.Domain.Tests.Unit.Builders;

internal class ContractBuilder
{
    private Mock<IContractNoChecker> _contractNoChecker;
    public ContractBuilder()
    {
        _contractNoChecker = new Mock<IContractNoChecker>();
        _contractNoChecker.Setup(c => c.IsDuplicated(It.IsAny<ContractNo>()))
            .ReturnsAsync(false);
    }

    public ContractBuilder WithDuplicateContractNo()
    {
        _contractNoChecker.Setup(c => c.IsDuplicated(It.IsAny<ContractNo>()))
            .ReturnsAsync(true);

        return this;
    }

    public Result<Contract> BuildOfDraft()
    {
        var contract =
            new Model.Contract.Builders.ContractBuilder(_contractNoChecker.Object)
            .WithContractNo(value: Constants.Contract.ContractNo)
            .WithAccountInfo(value: Constants.AccountInfo.Account)
            .WithLegalMerchant(c => c
                .WithName(Constants.Merchant.FirstName, Constants.Merchant.LastName)
                .WithEnName(Constants.Merchant.EnFirstName, Constants.Merchant.EnLastName)
                .WithFatherName(Constants.Merchant.FatherName, Constants.Merchant.EnFatherName)
                .WithBirthDate(Constants.Merchant.BirthDate)
                .WithNationalCode(Constants.Merchant.NationalCode)
                .WithCorporationNationalId(Constants.Merchant.CorporationNationalId)
                .WithRegistrationLocation(Constants.Merchant.RegistrationLocation)
                .WithRegistrationNumber(Constants.Merchant.RegistrationNumber)
                .WithRegistrationDate(Constants.Merchant.RegistrationDate))
            .WithShop(c => c
                .WithBusinessLicense(Constants.Shop.BusinessLicense)
                .WithNationalCode(Constants.Shop.NationalCode)
                .WithAddress(Constants.Shop.PostalCode, Constants.Shop.Address)
                .WithContactInfo(Constants.Shop.ShopPhoneNumber1)
                .WithShopName(Constants.Shop.ShopName, Constants.Shop.ShopEnName)
                .WithBusinessTypeId(Constants.Shop.BusinessTypeId)
                .WithSubBusinessTypeId(Constants.Shop.SubBusinessTypeId)
                .WithOwnerName(Constants.Shop.OwnerName, Constants.Shop.OwnerLastName)
                .WithReceiptName(Constants.Shop.ReceiptName)
                .WithPropertyTypeId(Constants.Shop.PropertyTypeId)
                .WithSuggestedPSPTypeId(Constants.Shop.SuggestedPSPTypeId)
                .WithProjectTypeId(Constants.Shop.ProjectTypeId)
                .WithGroupId(Constants.Shop.GroupId)
                .WithSupporter(Constants.Shop.Supporter))
            .BuildOfDraft().Result;

        return contract;
    }

    public Result<Contract> BuildOfComplete()
    {
        var contract =
            new Model.Contract.Builders.ContractBuilder(_contractNoChecker.Object)
            .WithContractNo(value: Constants.Contract.ContractNo)
            .WithAccountInfo(value: Constants.AccountInfo.Account)
            .WithActualMerchant(c => c
                .WithName(Constants.Merchant.FirstName, Constants.Merchant.LastName)
                .WithEnName(Constants.Merchant.EnFirstName, Constants.Merchant.EnLastName)
                .WithFatherName(Constants.Merchant.FatherName, Constants.Merchant.EnFatherName)
                .WithBirthDate(Constants.Merchant.BirthDate)
                .WithNationalCode(Constants.Merchant.NationalCode))
            .WithShop(c => c
                .WithBusinessLicense(Constants.Shop.BusinessLicense)
                .WithNationalCode(Constants.Shop.NationalCode)
                .WithAddress(Constants.Shop.PostalCode, Constants.Shop.Address)
                .WithContactInfo(Constants.Shop.ShopPhoneNumber1)
                .WithShopName(Constants.Shop.ShopName, Constants.Shop.ShopEnName)
                .WithBusinessTypeId(Constants.Shop.BusinessTypeId)
                .WithSubBusinessTypeId(Constants.Shop.SubBusinessTypeId)
                .WithOwnerName(Constants.Shop.OwnerName, Constants.Shop.OwnerLastName)
                .WithReceiptName(Constants.Shop.ReceiptName)
                .WithPropertyTypeId(Constants.Shop.PropertyTypeId)
                .WithSuggestedPSPTypeId(Constants.Shop.SuggestedPSPTypeId)
                .WithProjectTypeId(Constants.Shop.ProjectTypeId)
                .WithGroupId(Constants.Shop.GroupId)
                .WithSupporter(Constants.Shop.Supporter))
            .BuildOfComplete().Result;

        return contract;
    }

    public Result<Contract> BuildOfInitialComfirmation()
    {
        var contract = BuildOfDraft();

        contract.Value.InitialConfirmation();

        return contract;
    }

    public Result<Contract> BuildOfNeedToBeCorrectionState()
    {
        var contract = BuildOfComplete();

        contract.Value.NeedToBeCorrect();

        return contract;
    }

    public Result<Contract> BuildOfWaitingForTheDefinitionState()
    {
        var contract = BuildOfComplete();

        contract.Value.WaitingForTheDefinition();

        return contract;
    }

    public Result<Contract> BuildOfDefinitionState()
    {
        var contract = BuildOfWaitingForTheDefinitionState();

        contract.Value.DefinitionInSwitch();

        return contract;
    }

    public Result<Contract> BuildOfSerialAssegmentState()
    {
        var contract = BuildOfDefinitionState();

        contract.Value.SerialAssignment();

        return contract;
    }
}