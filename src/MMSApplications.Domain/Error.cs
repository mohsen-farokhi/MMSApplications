using FluentResults;

namespace MMSApplications.Domain;

public static class Errors
{
    public static class General
    {
        public static Result NotFound(string name)
        {
            return Result.Fail(string.Format
                (Resources.Messages.Validations.NotFound, GetResource(name)));
        }

        public static Result ValueIsInvalid(string name)
        {
            return Result.Fail(string.Format
                (Resources.Messages.Validations.RegularExpression, GetResource(name)));
        }

        public static Result ValueIsRequired(string name)
        {

            return Result.Fail(string.Format
                (Resources.Messages.Validations.Required, GetResource(name)));
        }

        public static Result InvalidMaxLength(string name, int maxLength)
        {
            return Result.Fail(string.Format
                (Resources.Messages.Validations.MaxLength, GetResource(name), maxLength));
        }

        public static Result InvalidMinLength(string name, int minLength)
        {
            return Result.Fail(string.Format
                (Resources.Messages.Validations.MinLength, GetResource(name), minLength));
        }

        public static Result Repetitive(string name)
        {
            return Result.Fail(string.Format
                (Resources.Messages.Validations.Repetitive, GetResource(name)));
        }

        public static Result InternalServerError()
        {
            return Result.Fail
                (Resources.Messages.Errors.UnexpectedError);
        }

        public static Result CellPhoneNumberAlreadyVerified()
        {
            return Result.Fail
                (Resources.Messages.Validations.CellPhoneNumberAlreadyVerified);
        }

        public static Result InvalidVerificationKey()
        {
            return Result.Fail
                (Resources.Messages.Validations.InvalidVerificationKey);
        }

        public static Result BadRequest()
        {
            return Result.Fail
                (Resources.Messages.Errors.BadRequest);
        }
    }

    public static class Contract
    {
        public static Result StateCannotBeChanged()
        {
            return Result.Fail
                (Resources.Messages.Validations.StateCannotBeChanged);
        }
    }

    public static string GetResource(string key)
    {
        key = char.ToUpper(key[0]) + key[1..];

        var value = 
            Resources.DataDictionary.ResourceManager.GetString(key);

        return value ?? key;
    }
}
