namespace MMSApplications.Domain.Services;

public interface ICellPhoneNumberChecker
{
    Task<bool> IsVerify(string cellPhoneNumber, string nationalCode);
}
