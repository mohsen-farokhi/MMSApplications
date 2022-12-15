using CSharpFunctionalExtensions;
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
    private List<Error> _errors = new();
    private readonly IContractNoChecker _contractNoChecker;

    public ContractBuilder(IContractNoChecker contractNoChecker)
    {
        _contractNoChecker = contractNoChecker;
    }

    public ContractBuilder WithContractNo(string value)
    {
        var contractNoResult = ContractNo.Create(value);

        if (contractNoResult.IsFailure)
            _errors.Add(contractNoResult.Error);
        else
            _contractNo = contractNoResult.Value;

        return this;
    }

    public ContractBuilder WithAccountInfo(string value)
    {
        var accountInfoResult = AccountInfo.Create(value);

        if (accountInfoResult.IsFailure)
            _errors.Add(accountInfoResult.Error);
        else
            _accountInfo = accountInfoResult.Value;

        return this;
    }

    public ContractBuilder WithLegalMerchant(Action<LegalMerchantBuilder> builder)
    {
        var legalMerchantBuilder = new LegalMerchantBuilder();
        builder.Invoke(legalMerchantBuilder);

        var result = legalMerchantBuilder.Build();

        if (result.IsFailure)
            _errors.AddRange(result.Error);
        else
            _legalMerchant = result.Value;

        return this;
    }

    public ContractBuilder WithActualMerchant(Action<ActualMerchantBuilder> builder)
    {
        var actualMerchantBuilder = new ActualMerchantBuilder();
        builder.Invoke(actualMerchantBuilder);

        var result = actualMerchantBuilder.Build();

        if (result.IsFailure)
            _errors.AddRange(result.Error);
        else
            _actualMerchant = result.Value;

        return this;
    }

    public ContractBuilder WithShop(Action<ShopBuilder> builder)
    {
        var shopBuilder = new ShopBuilder();
        builder.Invoke(shopBuilder);

        var result = shopBuilder.Build();

        if (result.IsFailure)
            _errors.AddRange(result.Error);
        else
            _shop = result.Value;

        return this;
    }

    public async Task<Result<Contract, Error[]>> BuildOfDraft()
    {
        if (await _contractNoChecker.IsDuplicated(_contractNo))
            _errors.Add(Errors.Contract.ContractNoWasDuplicated());

        if (_errors.Any())
            return _errors.ToArray();

        if (_legalMerchant != null)
        {
            var contract = Contract.Create
                (_legalMerchant, _accountInfo, _contractNo, _shop);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
        else
        {
            var contract = Contract.Create
                (_actualMerchant, _accountInfo, _contractNo, _shop);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
    }

    public async Task<Result<Contract, Error[]>> BuildOfComplete()
    {
        if (await _contractNoChecker.IsDuplicated(_contractNo))
            _errors.Add(Errors.Contract.ContractNoWasDuplicated());

        if (_errors.Any())
            return _errors.ToArray();

        if (_legalMerchant != null)
        {
            var contract = Contract.Complete
                (_legalMerchant, _accountInfo, _contractNo, _shop);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
        else
        {
            var contract = Contract.Complete
                (_actualMerchant, _accountInfo, _contractNo, _shop);

            if (contract.IsFailure)
            {
                _errors.Add(contract.Error);
                return _errors.ToArray();
            }

            return contract.Value;
        }
    }
}
