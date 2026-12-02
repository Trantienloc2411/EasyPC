namespace Shared.Application.Common;

public enum ErrorType
{
    None,
    Validation,   // -> 400
    Unauthorized, // -> 401
}

public class Result<T>
{
    private Result(bool isSuccess, T? value, IEnumerable<string>? errors, ErrorType errorType = ErrorType.None)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors ?? [];
        ErrorType = errorType;
    }
    
    public bool IsSuccess { get; }
    public ErrorType ErrorType { get; }
    public T? Value { get; }
    public IEnumerable<string> Errors { get; }

    public static Result<T> Success(T value, IEnumerable<string>? errors = null)
    {
        return new Result<T>(true, value, []);
    }

    public static Result<T> Failure(string error, ErrorType errorType = ErrorType.Validation)
    {
        return new Result<T>(false, default, new[] { error }, errorType);
    }

    public static Result<T> Failure(IEnumerable<string> errors, ErrorType errorType = ErrorType.Validation)
    {
        return new Result<T>(false, default, errors, errorType);
    }
}

public class Result
{
    private Result(bool isSuccess, IEnumerable<string>? errors)
    {
        (IsSuccess, Errors) = (isSuccess, errors);
    }
    
    public bool IsSuccess { get; set; }
    public IEnumerable<string> Errors { get; }

    public static Result Success()
    {
        return new Result(true, []);
    }

    public static Result Failure(string error)
    {
        return new Result(false, [error]);
    }

    public static Result Failure(IEnumerable<string> errors)
    {
        return new Result(false, errors);
    }
}