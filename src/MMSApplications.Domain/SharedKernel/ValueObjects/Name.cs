using FluentResults;
using Framework.Domain;

namespace MMSApplications.Domain.SharedKernel.ValueObjects
{
    public class Name : ValueObject
    {
        #region Constant(s)
        public const int MaxLength = 50;
        #endregion /Constant(s)

        public static Result<Name> Create(string value)
        {
            value = Framework.Core.String.Fix(value);

            if (value is null)
                return Errors.General.ValueIsRequired(nameof(Name));

            if (value.Length > MaxLength)
                return Errors.General.InvalidMaxLength
                    (nameof(Name), MaxLength);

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
