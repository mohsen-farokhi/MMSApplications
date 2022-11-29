using CSharpFunctionalExtensions;

namespace MMSApplications.Domain;

public sealed class Error : ValueObject
{
    public string Code { get; }
    public string Message { get; }

    internal Error(string code, string message)
    {
        Code = code;
        Message = message;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
    }
}

public static class Errors
{
    public static class Contract
    {
        public static Error StateCannotBeChanged() =>
            new Error("state.cannot.be.changed", "state cannot be changed");
    }

    public static class CellPhoneNumber
    {
        public static Error CellPhoneNumberAlreadyVerified() =>
            new Error("cellPhoneNumber.already.verified", "cell phone number already verified");

        public static Error InvalidVerificationKey() =>
            new Error("invalid.verification.key", "invalid verification key");
    }

    public static class General
    {
        public static Error NotFound(long? id = null)
        {
            string forId = id == null ? "" : $" for Id '{id}'";
            return new Error("record.not.found", $"Record not found{forId}");
        }

        public static Error ValueIsInvalid() =>
            new Error("value.is.invalid", "Value is invalid");

        public static Error ValueIsRequired(string name = null)
        {
            string value = name == null ? "Value " : name + " ";
            return new Error("value.is.required", $"{value} is required");
        }

        public static Error InvalidLength(string name = null)
        {
            string label = name == null ? " " : " " + name + " ";
            return new Error("invalid.string.length", $"Invalid{label}length");
        }

        public static Error CollectionIsTooSmall(int min, int current)
        {
            return new Error(
                "collection.is.too.small",
                $"The collection must contain {min} items or more. It contains {current} items.");
        }

        public static Error CollectionIsTooLarge(int max, int current)
        {
            return new Error(
                "collection.is.too.large",
                $"The collection must contain {max} items or more. It contains {current} items.");
        }

        public static Error InternalServerError(string message)
        {
            return new Error("internal.server.error", message);
        }
    }
}
