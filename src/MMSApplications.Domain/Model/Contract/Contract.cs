using CSharpFunctionalExtensions;
using Framework.Domain;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class Contract : AggregateRoot<long>
{
    public static Result<Contract> Create
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        if (merchant is null)
            return Result.Failure<Contract>("Merchant is required");

        if (accountInfo is null)
            return Result.Failure<Contract>("AccountInfo is required");

        if (contractNo is null)
            return Result.Failure<Contract>("ContractNo is required");

        if (shop is null)
            return Result.Failure<Contract>("Shop is required");

        return new Contract(merchant, accountInfo, contractNo, shop);
    }

    public Result<Contract> Complete
        (Merchant merchant, AccountInfo accountInfo,
        ContractNo contractNo, Shop shop)
    {
        var draftResult =
            Create(merchant, accountInfo, contractNo, shop);

        if (draftResult.IsFailure)
            return draftResult;

        var result = CanInitialConfirmation();

        if (result.IsFailure)
            return Result.Failure<Contract>(result.Error);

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

    private Result CanInitialConfirmation()
    {
        var result = State.CanChangeToInitialConfirmation(this);

        if (result.IsFailure)
            return result;

        return Result.Success();
    }

    private void InitialConfirmation()
    {
        var result = CanInitialConfirmation();

        if (result.IsFailure)
            throw new Exception(result.Error);

        State = new InitialConfirmation();
        Causes(new ChangedToInitialConfirmation(Id));
    }
}
