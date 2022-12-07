namespace MMSApplications.Domain.Tests.Unit.Builders;

internal class Constants
{
    public static class Shop
    {
        public const string BusinessLicense = "1234567";
        public const string NationalCode = "0550000933";
        public const string PostalCode = "1234567890";
        public const string Address = "address";
        public const string ShopPhoneNumber1 = "09120717168";
        public const string ShopPhoneNumber2 = "09120717169";
        public const string ShopName = "ShopName";
        public const string ShopEnName = "ShopEnName";
        public const short BusinessTypeId = 11;
        public const short SubBusinessTypeId = 12;
        public const string OwnerName = "OwnerName";
        public const string OwnerLastName = "OwnerLastName";
        public const string ReceiptName = "ReceiptName";
        public const int PropertyTypeId = 1;
        public const int SuggestedPSPTypeId = 2;
        public const short ProjectTypeId = 3;
        public const short GroupId = 4;
        public const string Supporter = "Supporter";
    }

    public static class Merchant
    {
        public const string FirstName = "FirstName";
        public const string LastName = "LastName";
        public const string EnFirstName = "EnFirstName";
        public const string EnLastName = "EnLastName";
        public const string FatherName = "FatherName";
        public const string EnFatherName = "EnFatherName";
        public const string NationalCode = "0550000933";
        public static DateTime BirthDate = DateTime.Now.AddYears(-30);
        public const string CorporationNationalId = "1234567890";
        public const string RegistrationNumber = "08976544";
        public static DateTime RegistrationDate = DateTime.Now.AddYears(5);
        public const string CorporationName = "CorporationName";
        public const string RegistrationLocation = "RegistrationLocation";
    }

    public static class Contract
    {
        public const string ContractNo = "123456789";
    }

    public static class AccountInfo
    {
        public const string Account = "0200111447003";
        public const string Iban = "590620000000200111447003";
    }
}
