using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.SharedKernel.ValueObjects
{
    public class PostalCode : ValueObject
    {
        #region Constant(s)
        public const int FixLength = 10;
        public const string RegularExpression = @"d{10}";
        #endregion /Constant(s)

        public static Result<PostalCode, Error> Create(string value)
        {
            value = Framework.Core.String.Fix(value);

            if (value is null)
                return Errors.General.ValueIsRequired();

            if (System.Text.RegularExpressions.Regex.IsMatch(value, RegularExpression) == false)
                return Errors.General.ValueIsInvalid();

            return new PostalCode(value);
        }

        private PostalCode()
        {
        }

        private PostalCode(string value)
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
