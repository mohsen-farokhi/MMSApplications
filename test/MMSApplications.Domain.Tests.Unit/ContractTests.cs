using FluentAssertions;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit;

public class ContractTests
{
    [Fact]
    public void Contract_is_created_with_constructor_values()
    {
        var contractResult = 
            new ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;
        contract.ContractNo.Value.Should().Be(Constants.Contract.ContractNo);
        contract.AccountInfo.Iban.Should().Be(Constants.AccountInfo.Iban);

        contract.Merchant.FirstName.Value.Should().Be(Constants.Merchant.FirstName);
        contract.Merchant.LastName.Value.Should().Be(Constants.Merchant.LastName);
        contract.Merchant.EnFirstName.Should().Be(Constants.Merchant.EnFirstName);
        contract.Merchant.EnLastName.Should().Be(Constants.Merchant.EnLastName);
        contract.Merchant.FatherName.Should().Be(Constants.Merchant.FatherName);
        contract.Merchant.EnFatherName.Should().Be(Constants.Merchant.EnFatherName);
        contract.Merchant.BirthDate?.Date.Should().Be(Constants.Merchant.BirthDate.Date);
        contract.Merchant.NationalCode.Value.Should().Be(Constants.Merchant.NationalCode);

        contract.Shop.Name.Value.Should().Be(Constants.Shop.ShopName);
        contract.Shop.EnName.Value.Should().Be(Constants.Shop.ShopEnName);
        contract.Shop.Supporter.Should().Be(Constants.Shop.Supporter);
        contract.Shop.Address.Value.Should().Be(Constants.Shop.Address);
        contract.Shop.BusinessLicense.Should().Be(Constants.Shop.BusinessLicense);
        contract.Shop.BusinessTypeId.Should().Be(Constants.Shop.BusinessTypeId);
        contract.Shop.ContactInfo.PhoneNumber1.Value.Should().Be(Constants.Shop.ShopPhoneNumber1);
        contract.Shop.ContactInfo.PhoneNumber2.Value.Should().Be(Constants.Shop.ShopPhoneNumber2);
        contract.Shop.GroupId.Should().Be(Constants.Shop.GroupId);
        contract.Shop.NationalCode.Value.Should().Be(Constants.Shop.NationalCode);
        contract.Shop.OwnerLastName.Value.Should().Be(Constants.Shop.OwnerLastName);
        contract.Shop.OwnerName.Value.Should().Be(Constants.Shop.OwnerName);
        contract.Shop.ProjectTypeId.Should().Be(Constants.Shop.ProjectTypeId);
        contract.Shop.PropertyTypeId.Should().Be(Constants.Shop.PropertyTypeId);
        contract.Shop.ReceiptName.Should().Be(Constants.Shop.ReceiptName);
        contract.Shop.SubBusinessTypeId.Should().Be(Constants.Shop.SubBusinessTypeId);
        contract.Shop.SuggestedPSPTypeId.Should().Be(Constants.Shop.SuggestedPSPTypeId);
    }


    [Fact]
    public void Contract_is_created_with_complete_values()
    {
        var contractResult = 
            new ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.ContractNo.Value.Should().Be(Constants.Contract.ContractNo);
        contract.AccountInfo.Iban.Should().Be(Constants.AccountInfo.Iban);

        contract.Merchant.FirstName.Value.Should().Be(Constants.Merchant.FirstName);
        contract.Merchant.LastName.Value.Should().Be(Constants.Merchant.LastName);
        contract.Merchant.EnFirstName.Should().Be(Constants.Merchant.EnFirstName);
        contract.Merchant.EnLastName.Should().Be(Constants.Merchant.EnLastName);
        contract.Merchant.FatherName.Should().Be(Constants.Merchant.FatherName);
        contract.Merchant.EnFatherName.Should().Be(Constants.Merchant.EnFatherName);
        contract.Merchant.BirthDate?.Date.Should().Be(Constants.Merchant.BirthDate.Date);
        contract.Merchant.NationalCode.Value.Should().Be(Constants.Merchant.NationalCode);

        contract.Shop.Name.Value.Should().Be(Constants.Shop.ShopName);
        contract.Shop.EnName.Value.Should().Be(Constants.Shop.ShopEnName);
        contract.Shop.Supporter.Should().Be(Constants.Shop.Supporter);
        contract.Shop.Address.Value.Should().Be(Constants.Shop.Address);
        contract.Shop.BusinessLicense.Should().Be(Constants.Shop.BusinessLicense);
        contract.Shop.BusinessTypeId.Should().Be(Constants.Shop.BusinessTypeId);
        contract.Shop.ContactInfo.PhoneNumber1.Value.Should().Be(Constants.Shop.ShopPhoneNumber1);
        contract.Shop.ContactInfo.PhoneNumber2.Value.Should().Be(Constants.Shop.ShopPhoneNumber2);
        contract.Shop.GroupId.Should().Be(Constants.Shop.GroupId);
        contract.Shop.NationalCode.Value.Should().Be(Constants.Shop.NationalCode);
        contract.Shop.OwnerLastName.Value.Should().Be(Constants.Shop.OwnerLastName);
        contract.Shop.OwnerName.Value.Should().Be(Constants.Shop.OwnerName);
        contract.Shop.ProjectTypeId.Should().Be(Constants.Shop.ProjectTypeId);
        contract.Shop.PropertyTypeId.Should().Be(Constants.Shop.PropertyTypeId);
        contract.Shop.ReceiptName.Should().Be(Constants.Shop.ReceiptName);
        contract.Shop.SubBusinessTypeId.Should().Be(Constants.Shop.SubBusinessTypeId);
        contract.Shop.SuggestedPSPTypeId.Should().Be(Constants.Shop.SuggestedPSPTypeId);
    }

    [Fact]
    public void Contract_with_a_duplicate_number_must_have_a_duplicate_contractNo_error()
    {
        var contractResult = 
            new ContractBuilder()
            .WithDuplicateContractNo()
            .BuildOfDraft();

        var error = contractResult.Error.FirstOrDefault
            (c => c.Code == Errors.Contract.ContractNoWasDuplicated().Code);

        error.Should().NotBeNull();
    }

    [Fact]
    public void Changed_need_to_correct_from_complete_state()
    {
        var contractResult = 
            new Builders.ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.State.Should().BeOfType<NeedToBeCorrected>();
    }

    [Fact]
    public void Changed_need_to_correct_from_draft_state()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.State.Should().BeOfType<NeedToBeCorrected>();
    }

    [Fact]
    public void Raised_changed_to_need_to_be_correction_event_with_changed_state_to_need_to_be_correction()
    {
        var contractResult = 
            new Builders.ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.GetChanges().Should().HaveCount(1);
        contract.GetChanges()[0].Should().BeOfType<ChangedToNeedBeCorrection>();
    }

    [Fact]
    public void Changed_to_initial_confirmation_from_draft()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;

        contract.InitialConfirmation();

        contract.State.Should().BeOfType<InitialConfirmation>();
    }

    [Fact]
    public void Changed_to_initial_confirmation_from_need_to_be_correction()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfNeedToBeCorrectionState();

        var contract = contractResult.Value;

        contract.InitialConfirmation();

        contract.State.Should().BeOfType<InitialConfirmation>();
    }

    [Fact]
    public void Raised_changed_to_initial_confirmation_event_with_changed_state_to_initial_confirmation()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;

        contract.InitialConfirmation();

        contract.GetChanges().Should().HaveCount(1);
        contract.GetChanges()[0].Should().BeOfType<ChangedToInitialConfirmation>();
    }
}