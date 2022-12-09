namespace MMSApplications.Domain.Services
{
    internal interface IContractNoGenerator
    {
        Task<string> Generate();
    }
}
