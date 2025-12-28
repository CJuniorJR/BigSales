namespace BigSales.Application.Shared;

public class Result
{
    public bool Succeeded { get; set; }
    public string[]? Errors { get; set; }

    public static Result Success() =>
        new Result { Succeeded = true, Errors = Array.Empty<string>() };

    public static Result Failure(params string[] errors) =>
        new Result { Succeeded = false, Errors = errors };
}

public class Result<T> : Result
{
    public T? Data { get; set; }

    public static Result<T> Success(T data) =>
        new Result<T> { Succeeded = true, Data = data, Errors = Array.Empty<string>() };

    public static new Result<T> Failure(params string[] errors) =>
        new Result<T> { Succeeded = false, Data = default, Errors = errors };
}