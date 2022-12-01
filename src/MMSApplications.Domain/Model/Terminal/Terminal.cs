using CSharpFunctionalExtensions;
using Framework.Domain;

namespace MMSApplications.Domain.Model.Terminal;

public class Terminal : AggregateRoot<long>
{
    #region Constant(s)
    public const int MerchantNoMaxLength = 20;
    public const int TerminalNoMaxLength = 20;
    #endregion /Constant(s)

    public static Result<Terminal, Error> Create
        (long contractId, string merchantNo, string terminalNo)
    {
        if (contractId <= 0)
            return Errors.General.ValueIsRequired("ContractId");

        // **************************************************
        merchantNo = Framework.Core.String.Fix(merchantNo);

        if (merchantNo is null)
            return Errors.General.ValueIsRequired("MerchantNo");

        if (merchantNo.Length > MerchantNoMaxLength)
            return Errors.General.InvalidLength("MerchantNo");
        // **************************************************
        terminalNo = Framework.Core.String.Fix(terminalNo);

        if (terminalNo is null)
            return Errors.General.ValueIsRequired("TerminalNo");

        if (terminalNo.Length > TerminalNoMaxLength)
            return Errors.General.InvalidLength("TerminalNo");
        // **************************************************

        // **************************************************

        return new Terminal(contractId, merchantNo,terminalNo);
    }

    private Terminal(long contractId, string merchantNo,string terminalNo)
    {
        ContractId = contractId;
        MerchantNo = merchantNo;
        TerminalNo = terminalNo;
    }

    private Terminal()
    {
    }

    public Result<bool, Error> CanTakhsis(string serial)
    {
        return true;
    }
    public void Assign(Device device)
    {
        if (device.IsHealthy)
        {
            //...
        }
    }

    public void Takhsis(string serialNo)
    {
        var check = CanTakhsis(serialNo);
        if (check.IsFailure)
            throw new InvalidOperationException(check.Error.Message);
        SerialNo = serialNo;

    }

    public long ContractId { get; private set; }
    public string MerchantNo { get; private set; }
    public string TerminalNo { get; private set; }
    public string SerialNo { get; private set; }
}
