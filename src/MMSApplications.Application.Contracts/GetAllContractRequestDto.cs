using Framework.Application.Paging;

namespace MMSApplications.Application.Contracts
{
    public class GetAllContractRequestDto : PagingRequest
    {
        public int? State { get; set; }
        public string? IBan { get; set; }
        public int? BankId { get; set; }
        public string? ShopName { get; set; }
    }
}
