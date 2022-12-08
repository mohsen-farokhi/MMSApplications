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

    public Contract()
    {
    }

    public ContractState State { get; private set; }
    public AccountInfo AccountInfo { get; private set; }
    public ContractNo ContractNo { get; private set; }
    public Shop Shop { get; private set; }

    private readonly MerchantContainer _merchant = new MerchantContainer();
    public Merchant Merchant
    {
        get => _merchant.Merchant;
        private set => _merchant.Merchant = value;
    }

    public virtual void NeedToBeCorrect()
    {
        if (State.CanChangeNeedToBeCorrect().IsSuccess)
        {
            State = new NeedToBeCorrected();
            Causes(new ChangedToNeedBeCorrection(Id));
        }
    }

    public void WaitingForTheDefinition()
    {
        if (State.CanChangeToWaitingForTheDefinition().IsSuccess)
        {
            State = new WaitingForTheDefinition();
            Causes(new ChangedToWaitingForTheDefinition(Id));
        }
    }

    public void DefinitionInSwitch() // via psp agent
    {
        State = new Defined();
        Causes(new ChangedToDefinitionInSwitch(Id));
    }

    public void SerialAssignment()
    {
        if (State.CanChangeToSerialAssignment().IsSuccess)
        {
            State = new SerialAssignment();
            Causes(new ChangedToSerialAssignment(Id));
        }
    }

    public void Install() // via pos transaction
    {
        State = new Installed();
        Causes(new ChangedToInstall(Id));
    }

    public void InitialConfirmation()
    {
        if (State.CanChangeToInitialConfirmation().IsSuccess)
        {
            State = new InitialConfirmation();
            Causes(new ChangedToInitialConfirmation(Id));
        }
    }
}
