using System.Text.Json.Serialization;

namespace RagChat.Application.Common;

public class Result
{
    public bool IsSuccess { get; set; }
    
    [JsonIgnore]
    public bool IsFailure => !IsSuccess;
    
    public Error Error { get; set; } = Error.None;

    [JsonConstructor]
    public Result()
    {
    }

    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException();

        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException();

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
}

public class Result<T> : Result
{
    public T? Value { get; set; }

    [JsonConstructor]
    public Result() : base()
    {
    }

    protected internal Result(T? value, bool isSuccess, Error error) : base(isSuccess, error)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(value, true, Error.None);
    public static new Result<T> Failure(Error error) => new(default, false, error);
}