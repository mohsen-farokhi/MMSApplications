namespace MMSApplications.Domain.Contracts;

public class ChangedToInitialConfirmation : StateChanged
{
    public ChangedToInitialConfirmation
        (long contractId, string cellPhoneNumber, string nationalCode) :
        base(contractId)
    {
        CellPhoneNumber = cellPhoneNumber;
        NationalCode = nationalCode;
    }

    public string CellPhoneNumber { get; private set; }
    public string NationalCode { get; private set; }
}
