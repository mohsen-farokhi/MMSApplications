using Framework.Domain;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ContractLog : VersionOf
{
    private ContractLog()
    {
    }

    public ContractLog(Contract contract) : base(contract.State.Value)
    {
        Data.Iban = contract.AccountInfo.Iban;
        Data.BankId = contract.AccountInfo.Bank.Value;
        Data.ShopName = contract.Shop.Name.Value;
        Data.ShopEnName = contract.Shop.EnName.Value;
        Data.OwnerName = contract.Shop.OwnerName.Value;
        Data.OwnerLastName = contract.Shop.OwnerLastName.Value;
        Data.ReceiptName = contract.Shop.ReceiptName.Value;
        Data.Supporter = contract.Shop.Supporter.Value;

        ModifiedDateTime = DateTime.Now;
    }

    public ContractLogData Data { get; set; } = new();
    public DateTime ModifiedDateTime { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Version;
        yield return ModifiedDateTime;
    }
}

public class ContractLogData
{
    public string Iban { get; set; }
    public int BankId { get; set; }
    public string ShopName { get; set; }
    public string ShopEnName { get; set; }
    public string OwnerName { get; set; }
    public string OwnerLastName { get; set; }
    public string ReceiptName { get; set; }
    public string Supporter { get; set; }
}
