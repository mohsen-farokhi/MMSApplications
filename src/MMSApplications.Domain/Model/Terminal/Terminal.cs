using FluentResults;
using Framework.Domain;

namespace MMSApplications.Domain.Model.Terminal;

public class Terminal : AggregateRoot<long>
{
    #region Constant(s)
    public const int MerchantNoMaxLength = 20;
    public const int TerminalNoMaxLength = 20;
    #endregion /Constant(s)

    public static Result<Terminal> Create
        (long? contractId, string merchantNo, string terminalNo)
    {
        if (contractId.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(contractId));

        // **************************************************
        merchantNo = Framework.Core.String.Fix(merchantNo);

        if (merchantNo is null)
            return Errors.General.ValueIsRequired(nameof(merchantNo));

        if (merchantNo.Length > MerchantNoMaxLength)
            return Errors.General.InvalidMaxLength
                (nameof(merchantNo), MerchantNoMaxLength);
        // **************************************************

        // **************************************************
        terminalNo = Framework.Core.String.Fix(terminalNo);

        if (terminalNo is null)
            return Errors.General.ValueIsRequired(nameof(terminalNo));

        if (terminalNo.Length > TerminalNoMaxLength)
            return Errors.General.InvalidMaxLength
                (nameof(terminalNo), TerminalNoMaxLength);
        // **************************************************

        return new Terminal(contractId.Value, merchantNo, terminalNo);
    }

    private Terminal(long contractId, string merchantNo, string terminalNo)
    {
        ContractId = contractId;
        MerchantNo = merchantNo;
        TerminalNo = terminalNo;
    }

    private Terminal()
    {
    }

    public long ContractId { get; private set; }
    public string MerchantNo { get; private set; }
    public string TerminalNo { get; private set; }
}
