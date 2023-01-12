using MMSApplications.Domain.Services;

namespace MMSApplications.Infrastructure.ACL;

public class CellPhoneNumberChecker : ICellPhoneNumberChecker
{
    public Task<bool> IsVerify
        (string cellPhoneNumber, string nationalCode)
    {
        return Task.FromResult(true);
    }
}
