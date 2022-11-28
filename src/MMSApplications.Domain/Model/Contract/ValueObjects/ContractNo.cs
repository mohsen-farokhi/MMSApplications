using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace MMSApplications.Domain.Model.Contract.ValueObjects
{
    public class ContractNo : ValueObject
    {
        public const string DigitOrDash = @"[\d-]+";
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
        private ContractNo(string value)
        {
            Value = value;
        }

        public static Result<ContractNo, Error> Create(string value)
        {
            if (value.Length < 6)
            {
                return Errors.General.InvalidLength();
            }
            if (!Regex.IsMatch(value, DigitOrDash))
            {
                return Errors.General.ValueIsInvalid();
            }

            return new ContractNo(value);
        }
        public string Value { get; set; }
    }
}
