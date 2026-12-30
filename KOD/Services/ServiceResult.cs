namespace BankZywnosci.Services;

public enum ServiceErrorType
{
    None,
    BadRequest,
    NotFound,
    Forbidden,
    Conflict
}

public record ServiceResult<T>(bool Success, T? Value, ServiceErrorType ErrorType = ServiceErrorType.None, string? ErrorMessage = null)
{
    public static ServiceResult<T> Ok(T value) => new(true, value);
    public static ServiceResult<T> Fail(ServiceErrorType errorType, string message) => new(false, default, errorType, message);
}

public record ServiceResult(bool Success, ServiceErrorType ErrorType = ServiceErrorType.None, string? ErrorMessage = null)
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(ServiceErrorType errorType, string message) => new(false, errorType, message);
}
