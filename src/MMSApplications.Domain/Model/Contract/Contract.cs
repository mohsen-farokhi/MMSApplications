using CSharpFunctionalExtensions;
using Framework.Domain;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class Contract : AggregateRoot<long>
{
    internal static Result<Contract, Error> Create
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        if (merchant is null)
            return Errors.General.ValueIsRequired(nameof(merchant));

        if (accountInfo is null)
            return Errors.General.ValueIsRequired(nameof(accountInfo));

        if (contractNo is null)
            return Errors.General.ValueIsRequired(nameof(contractNo));

        if (shop is null)
            return Errors.General.ValueIsRequired(nameof(shop));

        return new Contract(merchant, accountInfo, contractNo, shop);
    }

    internal static Result<Contract, Error> Complete
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        // **************************************************
        var draftResult =
            Create(merchant, accountInfo, contractNo, shop);

        if (draftResult.IsFailure)
            return draftResult;
        // **************************************************

        if (shop.BusinessLicense is null)
            return Errors.General.ValueIsRequired(nameof(shop.BusinessLicense));

        if (merchant.EnFirstName is null)
            return Errors.General.ValueIsInvalid(nameof(merchant.EnFirstName));

        if (merchant.EnLastName is null)
            return Errors.General.ValueIsInvalid(nameof(merchant.EnLastName));

        if (merchant.FatherName is null)
            return Errors.General.ValueIsInvalid(nameof(merchant.FatherName));

        if (merchant.EnFatherName is null)
            return Errors.General.ValueIsInvalid(nameof(merchant.EnFatherName));

        var contract = draftResult.Value;
        contract.State = new InitialConfirmation();

        return contract;
    }

    private Contract
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        Merchant = merchant;
        State = new Draft();
        AccountInfo = accountInfo;
        ContractNo = contractNo;
        Shop = shop;
    }

    private Contract()
    {
    }

    public ContractState State { get; private set; }
    public AccountInfo AccountInfo { get; private set; }
    public ContractNo ContractNo { get; private set; }
    public Shop Shop { get; private set; }

    private readonly MerchantContainer _merchant = new();
    public Merchant Merchant
    {
        get => _merchant.Merchant;
        private set => _merchant.Merchant = value;
    }

    public Result<bool, Error> NeedToBeCorrect()
    {
        var changeResult = State.CanChangeNeedToBeCorrect();

        if (changeResult.IsSuccess)
        {
            State = new NeedToBeCorrected();
            Causes(new ChangedToNeedBeCorrection(Id));
        }

        return changeResult;
    }

    public Result<bool, Error> WaitingForTheDefinition()
    {
        var changeResult = State.CanChangeToWaitingForTheDefinition();

        if (changeResult.IsSuccess)
        {
            State = new WaitingForTheDefinition();
            Causes(new ChangedToWaitingForTheDefinition(Id));
        }

        return changeResult;
    }

    public Result<bool, Error> DefinitionInSwitch() // via psp agent
    {
        var changeResult = State.CanChangeToDefinitionInSwitch();

        if (changeResult.IsSuccess)
        {
            State = new Defined();
            Causes(new ChangedToDefinitionInSwitch(Id));
        }

        return changeResult;
    }

    public Result<bool, Error> SerialAssignment()
    {
        var changeResult = State.CanChangeToSerialAssignment();

        if (changeResult.IsSuccess)
        {
            State = new SerialAssignment();
            Causes(new ChangedToSerialAssignment(Id));
        }

        return changeResult;
    }

    public Result<bool, Error> Install() // via pos transaction
    {
        var canChange = State.CanChangeToInstall();

        if (canChange.IsSuccess)
        {
            State = new Installed();
            Causes(new ChangedToInstall(Id));
        }

        return canChange;
    }

    public Result<bool, Error> InitialConfirmation()
    {
        var changeResult = State.CanChangeToInitialConfirmation();

        if (changeResult.IsSuccess)
        {
            State = new InitialConfirmation();
            Causes(new ChangedToInitialConfirmation(Id));
        }

        return changeResult;
    }
}
