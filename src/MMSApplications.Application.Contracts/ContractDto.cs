namespace MMSApplications.Application.Contracts
{
    public class ContractDto
    {
        public long Id { get; set; }
        public int State { get; set; }
        public string Iban { get; set; }
        public int BankId { get; set; }
        public string ShopName { get; set; }
    }
}
