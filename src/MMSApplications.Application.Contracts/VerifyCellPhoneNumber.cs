using Framework.Application;

namespace MMSApplications.Application.Contracts;

public class VerifyCellPhoneNumber : ICommand
{
    public VerifyCellPhoneNumber
        (long contractId, string cellPhoneNumber, string nationalCode)
    {
        ContractId = contractId;
        CellPhoneNumber = cellPhoneNumber;
        NationalCode = nationalCode;
    }

    public long ContractId { get; set; }
    public string CellPhoneNumber { get; set; }
    public string NationalCode { get; set; }
}
