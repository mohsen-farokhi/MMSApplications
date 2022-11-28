using CSharpFunctionalExtensions;
using Framework.Domain;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class Contract : AggregateRoot<long>
{
    public static Result<Contract, Error> Create(Merchant merchant)
    {
        if (merchant is null)
            return Errors.General.ValueIsRequired("Merchant");

        return new Contract(merchant);
    }

    private Contract(Merchant merchant)
    {
        Merchant = merchant;
        State = new Draft();
    }

    private Contract()
    {
    }

    public ContractState State { get; private set; }

    private readonly MerchantContainer _merchant;
    public Merchant Merchant
    {
        get => _merchant.Merchant;
        private set => _merchant.Merchant = value;
    }

    public void NeedToBeCorrect()
    {
        if (State.CanChangeNeedToBeCorrect(this))
        {
            State = new NeedToBeCorrected();
            Causes(new ChangedToNeedBeCorrection(Id));
        }
    }

    public void InitialConfirmation()
    {
        if (State.CanChangeToInitialConfirmation())
        {
            State = new InitialConfirmation();
            Causes(new ChangedToInitialConfirmation(Id));
        }
    }
}
