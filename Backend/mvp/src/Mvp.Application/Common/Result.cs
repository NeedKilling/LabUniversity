namespace Mvp.Application.Common;

public enum ResultStatus
{
    Success,
    NotFound,
    Conflict,
    Validation
}

/// <summary>
/// Результат операции без исключений: сервис возвращает статус, эндпоинт превращает его в HTTP-код.
/// </summary>
public class Result<T>
{
    protected Result(ResultStatus status, T? value, Error? error)
    {
        Status = status;
        Value = value;
        Error = error;
    }

    public ResultStatus Status { get; }

    public T? Value { get; }

    public Error? Error { get; }

    public bool IsSuccess => Status == ResultStatus.Success;

    public static Result<T> Success(T value) => new(ResultStatus.Success, value, null);

    public static Result<T> Failure(ResultStatus status, Error error) =>
        new(status, default, error);

    public static Result<T> NotFound(string message) =>
        Failure(ResultStatus.NotFound, new Error("not_found", message));

    public static Result<T> Conflict(string message) =>
        Failure(ResultStatus.Conflict, new Error("conflict", message));

    public static Result<T> Validation(string message) =>
        Failure(ResultStatus.Validation, new Error("validation", message));
}

public sealed record Error(string Code, string Message);

/// <summary>
/// Версия без значения — для операций, которым нечего вернуть, но важен исход.
/// </summary>
public class Result
{
    protected Result(ResultStatus status, Error? error)
    {
        Status = status;
        Error = error;
    }

    public ResultStatus Status { get; }

    public Error? Error { get; }

    public bool IsSuccess => Status == ResultStatus.Success;

    public static Result Success() => new(ResultStatus.Success, null);

    public static Result NotFound(string message) =>
        new(ResultStatus.NotFound, new Error("not_found", message));

    public static Result Conflict(string message) =>
        new(ResultStatus.Conflict, new Error("conflict", message));

    public static Result Validation(string message) =>
        new(ResultStatus.Validation, new Error("validation", message));
}
