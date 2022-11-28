using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.SharedKernel.ValueObjects
{
    public class NationalCode : ValueObject
    {
        #region Constant(s)
        public const int FixLength = 10;
        public const string RegularExpression = @"d{10}";
        #endregion /Constant(s)

        public static Result<NationalCode, Error> Create(string value)
        {
            value = Framework.Core.String.Fix(text: value);

            if (value is null)
                return Errors.General.ValueIsRequired();

            if (System.Text.RegularExpressions.Regex.IsMatch(value, RegularExpression) == false)
                return Errors.General.ValueIsInvalid();

            return new NationalCode(value);
        }

        private NationalCode()
        {
        }

        private NationalCode(string value)
        {
            Value = value;
        }

        public string Value { get; private set; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
