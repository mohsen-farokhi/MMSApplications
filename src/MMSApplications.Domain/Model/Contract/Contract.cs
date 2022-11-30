using CSharpFunctionalExtensions;
using Framework.Domain;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class Contract : AggregateRoot<long>
{
    public static Result<Contract, Error> Create
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        if (merchant is null)
            return Errors.General.ValueIsRequired("Merchant");

        if (accountInfo is null)
            return Errors.General.ValueIsRequired("AccountInfo");

        if (contractNo is null)
            return Errors.General.ValueIsRequired("ContractNo");

        if (shop is null)
            return Errors.General.ValueIsRequired("Shop");

        return new Contract(merchant, accountInfo, contractNo, shop);
    }

    public Result<Contract, Error> Complete
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        // **************************************************
        var draftResult =
            Create(merchant, accountInfo, contractNo, shop);

        if (draftResult.IsFailure)
            return draftResult;
        // **************************************************

        // **************************************************
        var canInitialResult = CanInitialConfirmation();

        if (canInitialResult.IsFailure)
            return canInitialResult.Error;
        // **************************************************

        InitialConfirmation();

        return new Contract(merchant, accountInfo, contractNo, shop);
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

    public Shop Shop { get; set; }

    private readonly MerchantContainer _merchant = new MerchantContainer();
    public Merchant Merchant
    {
        get => _merchant.Merchant;
        private set => _merchant.Merchant = value;
    }

    public void NeedToBeCorrect()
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

    public void DefinitionInSwitch()
    {   //via psp agent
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

    public void Install()
    {   //via pos transaction
        State = new Installed();
        Causes(new ChangedToInstall(Id));
    }

    private Result<bool, Error> CanInitialConfirmation()
    {
        var result = State.CanChangeToInitialConfirmation(this);

        if (result.IsFailure)
            return result;

        return true;
    }

    private void InitialConfirmation()
    {
        var result = CanInitialConfirmation();

        if (result.IsFailure)
            throw new Exception(result.Error.Message);

        State = new InitialConfirmation();
        Causes(new ChangedToInitialConfirmation(Id));
    }

}
