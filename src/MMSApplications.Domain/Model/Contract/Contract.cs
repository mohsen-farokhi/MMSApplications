using FluentResults;
using Framework.Domain;
using MMSApplications.Domain.Contracts;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace MMSApplications.Domain.Model.Contract;

public class Contract : AggregateRoot<long>
{
    internal static Result<Contract> Create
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

    internal static Result<Contract> Complete
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        // **************************************************
        var draftResult =
            Create(merchant, accountInfo, contractNo, shop);

        if (draftResult.IsFailed)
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
        contract.State = ContractStateFactory.Create<InitialConfirmation>();

        return contract;
    }

    private Contract
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        Merchant = merchant;
        State = ContractStateFactory.Create<Draft>();
        AccountInfo = accountInfo;
        ContractNo = contractNo;
        Shop = shop;

        _logs.Set(new ContractLog(this));
    }

    private Contract()
    {
    }

    public ContractState State { get; private set; }
    public AccountInfo AccountInfo { get; private set; }
    public ContractNo ContractNo { get; private set; }
    public Shop Shop { get; private set; }

    private readonly MerchantContainer _merchant = new();

    [NotMapped]
    public Merchant Merchant
    {
        get => _merchant.Merchant;
        private set => _merchant.Merchant = value;
    }

    private VersionArchive<ContractLog> _logs = new();

    public IReadOnlyCollection<ContractLog> Logs
    {
        get => _logs.Versions;
        set => _logs = new VersionArchive<ContractLog>(value.ToList());
    }
    
    public Result<bool> NeedToBeCorrect()
    {
        var changeResult = State.CanChangeNeedToBeCorrect();

        if (changeResult.IsSuccess)
        {
            State = ContractStateFactory.Create<NeedToBeCorrected>();
            Causes(new ChangedToNeedToBeCorrection(Id));

            _logs.Set(new ContractLog(this));
        }

        return changeResult;
    }

    public Result<bool> WaitingForTheDefinition()
    {
        var changeResult = State.CanChangeToWaitingForTheDefinition();

        if (changeResult.IsSuccess)
        {
            State = ContractStateFactory.Create<WaitingForTheDefinition>();
            Causes(new ChangedToWaitingForTheDefinition(Id));

            _logs.Set(new ContractLog(this));
        }

        return changeResult;
    }

    public Result<bool> DefinitionInSwitch() // via psp agent
    {
        var changeResult = State.CanChangeToDefinitionInSwitch();

        if (changeResult.IsSuccess)
        {
            State = ContractStateFactory.Create<Defined>();
            Causes(new ChangedToDefinitionInSwitch(Id));

            _logs.Set(new ContractLog(this));
        }

        return changeResult;
    }

    public Result<bool> SerialAssignment()
    {
        var changeResult = State.CanChangeToSerialAssignment();

        if (changeResult.IsSuccess)
        {
            State = ContractStateFactory.Create<SerialAssignment>();
            Causes(new ChangedToSerialAssignment(Id));

            _logs.Set(new ContractLog(this));
        }

        return changeResult;
    }

    public Result<bool> Install() // via pos transaction
    {
        var changeResult = State.CanChangeToInstall();

        if (changeResult.IsSuccess)
        {
            State = ContractStateFactory.Create<Installed>();
            Causes(new ChangedToInstall(Id));

            _logs.Set(new ContractLog(this));
        }

        return changeResult;
    }

    public Result<bool> InitialConfirmation()
    {
        var changeResult = State.CanChangeToInitialConfirmation();

        if (changeResult.IsSuccess)
        {
            State = ContractStateFactory.Create<InitialConfirmation>();

            Causes(new ChangedToInitialConfirmation(Id,
                Shop.ContactInfo.PhoneNumber.Value,
                Merchant.NationalCode.Value));

            _logs.Set(new ContractLog(this));
        }

        return changeResult;
    }
}
