using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Tests.Unit.Builders;

internal class ContractBuilder
{
    public Contract Build()
    {
        return Contract.Create
            (merchant: new MerchantBuilder().BuildOfActual(),
            accountInfo: AccountInfo.Create(Constants.Contract.AccountInfo).Value,
            contractNo: ContractNo.Create(Constants.Contract.ContractNo).Value,
            shop: new ShopBuilder().Build()).Value;
    }
}
