using FluentResults;

namespace Framework.Application;

public static class FluentResultExtentions
{
    public static CustomResult<T> ToMinify<T>(this Result<T> result)
    {
        return new CustomResult<T>
        {
            IsFailed = result.IsFailed,
            IsSuccess = result.IsSuccess,
            Successes = result.Successes.Select(c => c.Message).ToList(),
            Errors = result.Errors.Select(c => c.Message).ToList(),
            Value = result.Value,
        };
    }

    public static CustomResult ToMinify(this Result result)
    {
        return new CustomResult
        {
            IsFailed = result.IsFailed,
            IsSuccess = result.IsSuccess,
            Successes = result.Successes.Select(c => c.Message).ToList(),
            Errors = result.Errors.Select(c => c.Message).ToList(),
        };
    }

    public class CustomResult<T>
    {
        public T Value { get; set; }
        public bool IsFailed { get; set; }
        public bool IsSuccess { get; set; }
        public IList<string> Errors { get; set; }
        public IList<string> Successes { get; set; }
    }

    public class CustomResult
    {
        public bool IsFailed { get; set; }
        public bool IsSuccess { get; set; }
        public IList<string> Errors { get; set; }
        public IList<string> Successes { get; set; }
    }
}
