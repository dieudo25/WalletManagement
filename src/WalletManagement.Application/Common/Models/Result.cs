using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WalletManagement.Application.Common.Models;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    protected Result(bool isSuccess, T? value, Error? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result<T> Success(T value)
        => new(true, value, null);

    public static Result<T> Failure(Error error)
        => new(false, default, error);

    public static implicit operator Result<T>(T value)
        => Success(value);

    public static implicit operator Result<T>(Error error)
        => Failure(error);
}

public class Result : Result<bool>
{
    private Result(bool isSuccess, Error? error)
        : base(isSuccess, isSuccess, error) { }

    public static Result Success()
        => new(true, null);

    public static new Result Failure(Error error)
        => new(false, error);

    public static implicit operator Result(Error error)
        => Failure(error);
}
