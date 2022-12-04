using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.SharedKernel.ValueObjects
{
    public class Name : ValueObject
    {
        #region Constant(s)
        public const int MaxLength = 50;
        #endregion /Constant(s)

        public static Result<Name,Error> Create(string value)
        {
            value = Framework.Core.String.Fix(value);

            if (value is null)
                return Errors.General.ValueIsRequired("Name");

            if (value.Length > MaxLength)
                return Errors.General.InvalidLength("Name");

            return new Name(value);
        }

        private Name() { }
        private Name(string value)
        {
            Value = value;
        }

        public string Value { get; private set; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
