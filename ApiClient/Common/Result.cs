namespace Howestprime.Backoffice.ApiClient.Common;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public ProblemDetails? Error { get; }

    protected Result(bool isSuccess, ProblemDetails? error = null)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true);
    public static Result Failure(ProblemDetails error) => new(false, error);
    
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(ProblemDetails error) => Result<T>.Failure(error);
}

public class Result<T> : Result
{
    private readonly T? _value;
    
    public T Value => IsSuccess 
        ? _value! 
        : throw new InvalidOperationException("Cannot access Value on a failure result.");

    private Result(bool isSuccess, T? value = default, ProblemDetails? error = null) 
        : base(isSuccess, error)
    {
        _value = value;
    }

    public static Result<T> Success(T value) => new(true, value);
    public static new Result<T> Failure(ProblemDetails error) => new(false, default, error);
}
