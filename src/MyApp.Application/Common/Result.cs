namespace MyApp.Application.Common;

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public object? Data { get; private set; }

    protected Result(bool isSuccess, string? error, object? data)
    {
        IsSuccess = isSuccess;
        Error = error;
        Data = data;
    }

    public static Result Success(object data) => new(true, null, data);
    public static Result Success(object data, string message) => new(true, message, data);
    public static Result Failure(string error) => new(false, error, null);
    public static Result NotFound() => new(false, "Resource not found", null);
}

public class Result<T> : Result
{
    public new T? Data => (T?)base.Data;

    protected Result(bool isSuccess, string? error, T? data)
        : base(isSuccess, error, data) { }

    public static new Result<T> Success(T data) => new(true, null, data);
    public static new Result<T> Success(T data, string message) => new(true, message, data);
    public static new Result<T> Failure(string error) => new(false, error, default);
    public static new Result<T> NotFound() => new(false, "Resource not found", default);
}