namespace MEHWAR.Application.DTOs.Common;

public enum ErrorType
{
    None,
    Validation,
    Forbidden,
    NotFound
}

public record ServiceResult<T>(
    T? Value,
    ErrorType Error = ErrorType.None,
    string? Message = null)
{
    public static ServiceResult<T> Ok(T value) => new(value);

    public static ServiceResult<T> Fail(ErrorType error, string message) =>
        new(default, error, message);
}