using FluentResults;
using Framework.Application;
using MMSApplications.Application.Contracts;
using MMSApplications.Application.TestBuilders;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.Builders;

namespace MMSApplications.Application;

public class PlaceContractHandler :
    ICommandHandler<PlaceContract, long>
{
    private readonly IContractRepository _contractRepository;
    private readonly ContractBuilder _contractBuilder;

    public PlaceContractHandler
        (IContractRepository contractRepository,
        ContractBuilder contractBuilder)
    {
        _contractRepository = contractRepository;
        _contractBuilder = contractBuilder;
    }

    public async Task<Result<long>> Handle(PlaceContract command)
    {
        var contractResult = await _contractBuilder
            .WithContractNo(value: Constants.Contract.ContractNo)
            .WithAccountInfo(value: Constants.AccountInfo.Account)
            .WithLegalMerchant(c => c
                .WithName(Constants.Merchant.FirstName, Constants.Merchant.LastName)
                .WithEnName(Constants.Merchant.EnFirstName, Constants.Merchant.EnLastName)
                .WithFatherName(Constants.Merchant.FatherName, Constants.Merchant.EnFatherName)
                .WithBirthDate(Constants.Merchant.BirthDate)
                .WithNationalCode(Constants.Merchant.NationalCode)
                .WithCorporationName(Constants.Merchant.CorporationName)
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
            .BuildOfDraft();

        if (contractResult.IsFailed)
            return contractResult.ToResult();

        await _contractRepository.InsertAsync(contractResult.Value);
        await _contractRepository.UnitOfWork.CommitAsync();
        
        return Result.Ok(contractResult.Value.Id)
            .WithSuccess(Resources.Messages.Successes.SuccessOperation);
    }
}
