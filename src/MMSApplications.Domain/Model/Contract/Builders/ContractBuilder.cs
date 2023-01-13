using FluentResults;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.Services;

namespace MMSApplications.Domain.Model.Contract.Builders;

public class ContractBuilder
{
    private ContractNo _contractNo;
    private AccountInfo _accountInfo;
    private LegalMerchant _legalMerchant;
    private ActualMerchant _actualMerchant;
    private Shop _shop;
    private Result _result = new();
    private readonly IContractNoChecker _contractNoChecker;

    public ContractBuilder(IContractNoChecker contractNoChecker)
    {
        _contractNoChecker = contractNoChecker;
    }

    public ContractBuilder WithContractNo(string value)
    {
        var contractNoResult = ContractNo.Create(value);

        if (contractNoResult.IsFailed)
            _result.WithErrors(contractNoResult.Errors);
        else
            _contractNo = contractNoResult.Value;

        return this;
    }

    public ContractBuilder WithAccountInfo(string value)
    {
        var accountInfoResult = AccountInfo.Create(value);

        if (accountInfoResult.IsFailed)
            _result.WithErrors(accountInfoResult.Errors);
        else
            _accountInfo = accountInfoResult.Value;

        return this;
    }

    public ContractBuilder WithLegalMerchant
        (Action<LegalMerchantBuilder> builder)
    {
        var legalMerchantBuilder = new LegalMerchantBuilder();
        builder.Invoke(legalMerchantBuilder);

        var result = legalMerchantBuilder.Build();

        if (result.IsFailed)
            _result.WithErrors(result.Errors);
        else
            _legalMerchant = result.Value;

        return this;
    }

    public ContractBuilder WithActualMerchant
        (Action<ActualMerchantBuilder> builder)
    {
        var actualMerchantBuilder = new ActualMerchantBuilder();
        builder.Invoke(actualMerchantBuilder);

        var result = actualMerchantBuilder.Build();

        if (result.IsFailed)
            _result.WithErrors(result.Errors);
        else
            _actualMerchant = result.Value;

        return this;
    }

    public ContractBuilder WithShop(Action<ShopBuilder> builder)
    {
        var shopBuilder = new ShopBuilder();
        builder.Invoke(shopBuilder);

        var result = shopBuilder.Build();

        if (result.IsFailed)
            _result.WithErrors(result.Errors);
        else
            _shop = result.Value;

        return this;
    }

    public async Task<Result<Contract>> BuildOfDraft()
    {
        if (_result.IsFailed)
            return _result;

        if (await _contractNoChecker.IsDuplicated(_contractNo))
            return Errors.General.Repetitive("contractNo");

        if (_legalMerchant != null)
        {
            var contract = Contract.Create
                (_legalMerchant, _accountInfo, _contractNo, _shop);

            return contract;
        }
        else
        {
            var contract = Contract.Create
                (_actualMerchant, _accountInfo, _contractNo, _shop);

            return contract;
        }
    }

    public async Task<Result<Contract>> BuildOfComplete()
    {
        if (_result.IsFailed)
            return _result;

        if (await _contractNoChecker.IsDuplicated(_contractNo))
            return Errors.General.Repetitive("contractNo");

        if (_legalMerchant != null)
        {
            var contract = Contract.Complete
                (_legalMerchant, _accountInfo, _contractNo, _shop);

            return contract;
        }
        else
        {
            var contract = Contract.Complete
                (_actualMerchant, _accountInfo, _contractNo, _shop);

            return contract;
        }
    }
}
