using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace MMSApplications.Domain.SharedKernel.ValueObjects
{
    public class CellPhoneNumber : ValueObject
    {
        #region Constant(s)
        public const int FixLength = 11;
        public const int VerificationKeyFixLength = 6;
        public const string RegularExpression = @"09\d{9}";
        #endregion /Constant(s)

        public static Result<CellPhoneNumber, Error> Create(string value)
        {
            value = Framework.Core.String.Fix(value);

            if (value is null)
                return Errors.General.ValueIsRequired(nameof(CellPhoneNumber));

            if (Regex.IsMatch(value, RegularExpression) == false)
                return Errors.General.ValueIsInvalid(nameof(CellPhoneNumber));

            return new CellPhoneNumber(value);
        }

        private CellPhoneNumber()
        {
        }

        private CellPhoneNumber(string value)
        {
            Value = value;
            IsVerified = false;
            VerificationKey = GetVerificationKey();

        }

        private CellPhoneNumber
            (string value, bool isVerified, string verificationKey) : this(value: value)
        {
            IsVerified = isVerified;
            VerificationKey = verificationKey;
        }

        public string Value { get; private set; }
        public bool IsVerified { get; private set; }
        public string VerificationKey { get; private set; }

        public string GetVerificationKey()
        {
            string result = Guid.NewGuid()
                .ToString().Replace("-", string.Empty)
                .Substring(startIndex: 0, length: VerificationKeyFixLength);

            return result;
        }

        public Result<CellPhoneNumber, Error> Verify()
        {
            if (IsVerified == true)
                return Errors.CellPhoneNumber.CellPhoneNumberAlreadyVerified();

            return new CellPhoneNumber
                (value: Value, isVerified: true, verificationKey: VerificationKey);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
            yield return IsVerified;
            yield return VerificationKey;
        }

        public Result<CellPhoneNumber, Error> VerifyByKey(string verificationKey)
        {
            if (string.Compare(VerificationKey, verificationKey, ignoreCase: false) != 0)
                return Errors.CellPhoneNumber.InvalidVerificationKey();

            return Verify();
        }

        public override string ToString()
        {
            return Value;
        }

    }
}
