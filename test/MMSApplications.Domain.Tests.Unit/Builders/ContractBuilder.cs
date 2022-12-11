using CSharpFunctionalExtensions;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using Moq;

namespace MMSApplications.Domain.Tests.Unit.Builders;

internal class ContractBuilder
{
    private Mock<IContractRepository> _contractRepostiroy;
    public ContractBuilder()
    {
        _contractRepostiroy = new Mock<IContractRepository>();
        _contractRepostiroy.Setup(c => c.HasContractNo(It.IsAny<ContractNo>()))
            .ReturnsAsync(false);
    }

    public ContractBuilder WithDuplicateContractNo()
    {
        _contractRepostiroy.Setup(c => c.HasContractNo(It.IsAny<ContractNo>()))
            .ReturnsAsync(true);

        return this;
    }

    public Result<Contract, Error[]> BuildOfDraft()
    {
        var contract =
            new Model.Contract.ContractBuilder(_contractRepostiroy.Object)
            .WithContractNo(value: Constants.Contract.ContractNo)
            .WithAccountInfo(value: Constants.AccountInfo.Account)
            .WithLegalMerchant(c =>
            {
                c.FirstName = Constants.Merchant.FirstName;
                c.LastName = Constants.Merchant.LastName;
                c.EnFirstName = Constants.Merchant.EnFirstName;
                c.FatherName = Constants.Merchant.FatherName;
                c.EnFatherName = Constants.Merchant.EnFatherName;
                c.EnLastName = Constants.Merchant.EnLastName;
                c.BirthDate = Constants.Merchant.BirthDate;
                c.NationalCode = Constants.Merchant.NationalCode;
            })
            .WithShop(c =>
            {
                c.BusinessLicense = Constants.Shop.BusinessLicense;
                c.NationalCode = Constants.Shop.NationalCode;
                c.PostalCode = Constants.Shop.PostalCode;
                c.Address = Constants.Shop.Address;
                c.PhoneNumber1 = Constants.Shop.ShopPhoneNumber1;
                c.PhoneNumber2 = Constants.Shop.ShopPhoneNumber2;
                c.Name = Constants.Shop.ShopName;
                c.EnName = Constants.Shop.ShopEnName;
                c.BusinessTypeId = Constants.Shop.BusinessTypeId;
                c.SubBusinessTypeId = Constants.Shop.SubBusinessTypeId;
                c.OwnerName = Constants.Shop.OwnerName;
                c.OwnerLastName = Constants.Shop.OwnerLastName;
                c.ReceiptName = Constants.Shop.ReceiptName;
                c.PropertyTypeId = Constants.Shop.PropertyTypeId;
                c.SuggestedPSPTypeId = Constants.Shop.SuggestedPSPTypeId;
                c.ProjectTypeId = Constants.Shop.ProjectTypeId;
                c.GroupId = Constants.Shop.GroupId;
                c.Supporter = Constants.Shop.Supporter;
            }).BuildOfDraft();

        if (contract.IsFailure)
            return contract.Error;

        return contract.Value;
    }

    public Result<Contract, Error[]> BuildOfComplete()
    {
        var contract =
            new Model.Contract.ContractBuilder(_contractRepostiroy.Object)
            .WithContractNo(value: Constants.Contract.ContractNo)
            .WithAccountInfo(value: Constants.AccountInfo.Account)
            .WithLegalMerchant(c =>
            {
                c.FirstName = Constants.Merchant.FirstName;
                c.LastName = Constants.Merchant.LastName;
                c.EnFirstName = Constants.Merchant.EnFirstName;
                c.FatherName = Constants.Merchant.FatherName;
                c.EnFatherName = Constants.Merchant.EnFatherName;
                c.EnLastName = Constants.Merchant.EnLastName;
                c.BirthDate = Constants.Merchant.BirthDate;
                c.NationalCode = Constants.Merchant.NationalCode;
            })
            .WithShop(c =>
            {
                c.BusinessLicense = Constants.Shop.BusinessLicense;
                c.NationalCode = Constants.Shop.NationalCode;
                c.PostalCode = Constants.Shop.PostalCode;
                c.Address = Constants.Shop.Address;
                c.PhoneNumber1 = Constants.Shop.ShopPhoneNumber1;
                c.PhoneNumber2 = Constants.Shop.ShopPhoneNumber2;
                c.Name = Constants.Shop.ShopName;
                c.EnName = Constants.Shop.ShopEnName;
                c.BusinessTypeId = Constants.Shop.BusinessTypeId;
                c.SubBusinessTypeId = Constants.Shop.SubBusinessTypeId;
                c.OwnerName = Constants.Shop.OwnerName;
                c.OwnerLastName = Constants.Shop.OwnerLastName;
                c.ReceiptName = Constants.Shop.ReceiptName;
                c.PropertyTypeId = Constants.Shop.PropertyTypeId;
                c.SuggestedPSPTypeId = Constants.Shop.SuggestedPSPTypeId;
                c.ProjectTypeId = Constants.Shop.ProjectTypeId;
                c.GroupId = Constants.Shop.GroupId;
                c.Supporter = Constants.Shop.Supporter;
            }).BuildOfComplete();

        if (contract.IsFailure)
            return contract.Error;

        return contract.Value;
    }

    public Result<Contract, Error[]> BuildOfNeedToBeCorrectionState()
    {
        var contract = BuildOfComplete();

        contract.Value.NeedToBeCorrect();
        contract.Value.ClearChanges();

        return contract;
    }

    public Result<Contract, Error[]> BuildOfWaitingForTheDefinitionState()
    {
        var contract = BuildOfComplete();

        contract.Value.WaitingForTheDefinition();
        contract.Value.ClearChanges();

        return contract;
    }
}
